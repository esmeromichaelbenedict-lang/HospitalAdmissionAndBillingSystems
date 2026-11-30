using System;
using System.Collections.Generic;
using System.Data;
using HospitalPRAC.Model;
using Microsoft.Data.SqlClient;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public class DiagnosisRepository : IDiagnosisRepository
    {
        public List<DiagnosisPatientRecord> SearchAdmittedPatients(string keyword)
        {
            const string sql = @"
SELECT  a.admission_id,
        p.PatientID,
        COALESCE(NULLIF(p.FullName, ''),
                 NULLIF(LTRIM(RTRIM(CONCAT(p.FirstName, ' ', p.LastName))), ''),
                 'Unknown Patient') AS FullName,
        p.Age,
        p.Sex,
        p.DateOfBirth,
        r.room_number,
        b.bed_number,
        a.admission_datetime,
        d.doctor_id AS physician_id,
        d.doctor_name,
        p.Allergies
FROM    admissions a
INNER JOIN Patient p ON p.PatientID = a.PatientID
LEFT JOIN rooms r    ON r.room_id = a.room_id
LEFT JOIN Beds b     ON b.bed_id = a.bed_id
LEFT JOIN doctors d  ON d.doctor_id = a.attending_physician_id
WHERE   a.status = 'Admitted'
  AND  (@keyword = ''
        OR p.FullName LIKE @like
        OR CONCAT(p.FirstName, ' ', p.LastName) LIKE @like
        OR CAST(a.admission_id AS VARCHAR(10)) = @keyword
        OR CAST(p.PatientID AS VARCHAR(10)) = @keyword)
ORDER BY a.admission_datetime DESC;";

            var list = new List<DiagnosisPatientRecord>();
            string text = (keyword ?? "").Trim();

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@keyword", SqlDbType.NVarChar, 100).Value = text;
            command.Parameters.Add("@like", SqlDbType.NVarChar, 102).Value = "%" + text + "%";

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                string room = reader["room_number"] as string ?? "";
                string bed = reader["bed_number"] is int bedNumber ? bedNumber.ToString() : "";

                list.Add(new DiagnosisPatientRecord
                {
                    AdmissionId = (int)reader["admission_id"],
                    PatientId = (int)reader["PatientID"],
                    FullName = reader["FullName"] as string ?? "",
                    Age = reader["Age"] as int?,
                    Sex = reader["Sex"] as string ?? "",
                    BirthDate = reader["DateOfBirth"] as DateTime?,
                    RoomBed = bed == "" ? room : room + " / " + bed,
                    AdmissionDate = (DateTime)reader["admission_datetime"],
                    AttendingPhysicianId = reader["physician_id"] as int?,
                    AttendingPhysician = reader["doctor_name"] as string ?? "",
                    Allergies = reader["Allergies"] as string ?? ""
                });
            }

            return list;
        }

        public List<DiagnosisDoctorItem> GetAttendingDoctors()
        {
            const string sql = @"
SELECT  doctor_id, doctor_name
FROM    doctors
WHERE   doctor_type = 'Attending'
ORDER BY doctor_name;";

            var list = new List<DiagnosisDoctorItem>();

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            using var command = new SqlCommand(sql, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new DiagnosisDoctorItem
                {
                    DoctorId = (int)reader["doctor_id"],
                    DoctorName = (string)reader["doctor_name"]
                });
            }

            return list;
        }

        public bool Add(DiagnosisInput input)
        {
            // Magse-save lang kung naka-admit pa ang patient
            const string sql = @"
INSERT INTO diagnoses (admission_id, diagnosis, diagnosis_type, doctor_id, severity, notes)
SELECT  @admissionId, @diagnosis, @type, @doctorId, @severity, @notes
WHERE   EXISTS (SELECT 1 FROM admissions
                WHERE admission_id = @admissionId AND status = 'Admitted');";

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@admissionId", SqlDbType.Int).Value = input.AdmissionId;
            command.Parameters.Add("@diagnosis", SqlDbType.NVarChar, 500).Value = input.Diagnosis.Trim();
            command.Parameters.Add("@type", SqlDbType.NVarChar, 30).Value = input.DiagnosisType;
            command.Parameters.Add("@doctorId", SqlDbType.Int).Value = input.DoctorId;
            command.Parameters.Add("@severity", SqlDbType.NVarChar, 20).Value = input.Severity;
            command.Parameters.Add("@notes", SqlDbType.NVarChar, 1000).Value =
                string.IsNullOrWhiteSpace(input.Notes) ? DBNull.Value : input.Notes.Trim();

            connection.Open();
            return command.ExecuteNonQuery() > 0;
        }
    }
}