using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using HospitalPRAC.Model;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public class DischargeRepository
    {
        private readonly string _connectionString = DbConfig.ConnectionString;

        public DischargeRepository()
        {

        }

        public DischargeRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Search all discharged patients
        public List<DischargedPatientRecord> SearchDischargedPatients(string keyword)
        {
            var patients = new List<DischargedPatientRecord>();

            const string sql = @"
                SELECT
                    a.admission_id,
                    p.PatientID,
                    p.FullName,
                    CONCAT(
                        ISNULL(r.room_number, ''),
                        ' / Bed ',
                        ISNULL(CONVERT(varchar, b.bed_number), '')
                    ) AS RoomBed,
                    COALESCE(a.admission_datetime, a.admission_date) AS AdmissionDate,
                    a.discharge_datetime AS DischargeDate,
                    p.ContactNumber,
                    p.Age,
                    p.Sex,
                    p.DateOfBirth,
                    p.Address,
                    COALESCE(d1.doctor_name, d2.doctor_name, '') AS AttendingPhysician,
                    p.Allergies,
                    a.reason_for_admission AS ChiefComplaint,
                    a.status
                FROM admissions a
                INNER JOIN Patient p ON a.PatientID = p.PatientID
                LEFT JOIN Beds b ON a.bed_id = b.bed_id
                LEFT JOIN rooms r ON a.room_id = r.room_id
                LEFT JOIN doctors d1 ON a.attending_physician_id = d1.doctor_id
                LEFT JOIN doctors d2 ON a.doctor_id = d2.doctor_id
                WHERE a.status = 'Discharged'
                AND (
                    @keyword = ''
                    OR p.FullName LIKE @search
                    OR CONVERT(varchar, p.PatientID) LIKE @search
                    OR CONVERT(varchar, a.admission_id) LIKE @search
                )
                ORDER BY a.discharge_datetime DESC;";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@keyword", keyword ?? "");
                cmd.Parameters.AddWithValue("@search", "%" + (keyword ?? "") + "%");

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        patients.Add(new DischargedPatientRecord
                        {
                            AdmissionId = Convert.ToInt32(reader["admission_id"]),
                            PatientId = Convert.ToInt32(reader["PatientID"]),
                            FullName = reader["FullName"]?.ToString() ?? "",
                            RoomBed = reader["RoomBed"]?.ToString() ?? "",

                            AdmissionDate = reader["AdmissionDate"] == DBNull.Value
                                ? DateTime.MinValue
                                : Convert.ToDateTime(reader["AdmissionDate"]),

                            DischargeDate = reader["DischargeDate"] == DBNull.Value
                                ? null
                                : Convert.ToDateTime(reader["DischargeDate"]),

                            ContactNumber = reader["ContactNumber"]?.ToString() ?? "",

                            Age = reader["Age"] == DBNull.Value
                                ? null
                                : Convert.ToInt32(reader["Age"]),

                            Sex = reader["Sex"]?.ToString() ?? "",

                            BirthDate = reader["DateOfBirth"] == DBNull.Value
                                ? null
                                : Convert.ToDateTime(reader["DateOfBirth"]),

                            Address = reader["Address"]?.ToString() ?? "",
                            AttendingPhysician = reader["AttendingPhysician"]?.ToString() ?? "",
                            Allergies = reader["Allergies"]?.ToString() ?? "",
                            ChiefComplaint = reader["ChiefComplaint"]?.ToString() ?? "",
                            Status = reader["status"]?.ToString() ?? ""
                        });
                    }
                }
            }

            return patients;
        }

        // Get diagnoses of a specific admission
        public List<PatientDiagnosisRecord> GetDiagnoses(int admissionId)
        {
            var diagnoses = new List<PatientDiagnosisRecord>();

            const string sql = @"
                SELECT
                    dg.diagnosis,
                    dg.diagnosis_type,
                    dg.severity,
                    d.doctor_name,
                    dg.notes,
                    dg.created_at
                FROM diagnoses dg
                LEFT JOIN doctors d ON dg.doctor_id = d.doctor_id
                WHERE dg.admission_id = @admissionId
                ORDER BY dg.created_at DESC;";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@admissionId", admissionId);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        diagnoses.Add(new PatientDiagnosisRecord
                        {
                            Diagnosis = reader["diagnosis"]?.ToString() ?? "",
                            DiagnosisType = reader["diagnosis_type"]?.ToString() ?? "",
                            Severity = reader["severity"]?.ToString() ?? "",
                            DoctorName = reader["doctor_name"]?.ToString() ?? "",
                            Notes = reader["notes"]?.ToString() ?? "",

                            CreatedAt = reader["created_at"] == DBNull.Value
                                ? DateTime.MinValue
                                : Convert.ToDateTime(reader["created_at"])
                        });
                    }
                }
            }

            return diagnoses;
        }

        // Check whether admission is already discharged
        public bool IsDischarged(int admissionId, string dischargedStatus)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM admissions
                WHERE admission_id = @id
                AND ISNULL(status, '') = @discharged;";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", admissionId);
                cmd.Parameters.AddWithValue("@discharged", dischargedStatus);

                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // Discharge admission and release bed in one transaction
        public int DischargeAdmission(
            int admissionId,
            DateTime dischargedAt,
            string dischargedStatus,
            string openBedStatus)
        {
            const string sql = @"
                UPDATE Beds
                SET status = @openBed
                WHERE bed_id = (
                    SELECT bed_id
                    FROM admissions
                    WHERE admission_id = @id
                )
                AND EXISTS (
                    SELECT 1
                    FROM admissions
                    WHERE admission_id = @id
                    AND ISNULL(status, '') <> @discharged
                );

                UPDATE admissions
                SET status = @discharged,
                    discharge_datetime = @at
                WHERE admission_id = @id
                AND ISNULL(status, '') <> @discharged;";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        int updated;

                        using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", admissionId);
                            cmd.Parameters.AddWithValue("@discharged", dischargedStatus);
                            cmd.Parameters.AddWithValue("@openBed", openBedStatus);
                            cmd.Parameters.AddWithValue("@at", dischargedAt);

                            updated = cmd.ExecuteNonQuery();
                        }

                        tx.Commit();

                        return updated > 0 ? 1 : 0;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}