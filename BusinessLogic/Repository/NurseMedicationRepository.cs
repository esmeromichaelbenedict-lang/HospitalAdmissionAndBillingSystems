using HospitalPRAC.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public class NurseMedicationRepository
    {
        // PALITAN: parehong connection string na gamit ng MedicationRepository mo
        private readonly string _connectionString = DbConfig.ConnectionString;

        // ===== Medication orders ng isang admission sa napiling araw =====

        public List<MedicationOrderRecord> GetOrders(int admissionId, DateTime date)
        {
            const string sql = @"
                SELECT  am.admission_medicine_id,
                        m.medicine_name,
                        am.dose, am.route, am.frequency,
                        am.start_date, am.end_date, am.administration_time,
                        last.administered_datetime AS last_given,
                        last.nurse_name            AS last_given_by
                FROM admission_medicines am
                INNER JOIN Medicines m ON m.medicine_id = am.medicine_id
                OUTER APPLY (
                    SELECT TOP 1 ma.administered_datetime, n.nurse_name
                    FROM medication_administrations ma
                    LEFT JOIN nurses n ON n.nurse_id = ma.nurse_id
                    WHERE ma.admission_medicine_id = am.admission_medicine_id
                    ORDER BY ma.administered_datetime DESC
                ) last
                WHERE am.admission_id = @admission_id
                  AND am.dose IS NOT NULL                                  -- medication orders lang, hindi billing-only rows
                  AND (am.start_date IS NULL OR am.start_date <= @date)
                  AND (am.end_date   IS NULL OR am.end_date   >= @date)
                ORDER BY am.administration_time, m.medicine_name;";

            var list = new List<MedicationOrderRecord>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@admission_id", SqlDbType.Int).Value = admissionId;
                cmd.Parameters.Add("@date", SqlDbType.Date).Value = date.Date;

                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new MedicationOrderRecord
                        {
                            AdmissionMedicineId = Convert.ToInt32(r["admission_medicine_id"]),
                            MedicineName = Str(r, "medicine_name"),
                            Dose = Str(r, "dose"),
                            Route = Str(r, "route"),
                            Frequency = Str(r, "frequency"),
                            StartDate = r["start_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["start_date"]),
                            EndDate = r["end_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["end_date"]),
                            AdministrationTime = r["administration_time"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)r["administration_time"],
                            LastGiven = r["last_given"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r["last_given"]),
                            LastGivenBy = Str(r, "last_given_by")
                        });
                    }
                }
            }

            return list;
        }

        // ===== Nurse dropdown =====

        public List<NurseOption> GetActiveNurses()
        {
            const string sql = @"
                SELECT nurse_id, nurse_name
                FROM nurses
                WHERE is_active = 1
                ORDER BY nurse_name;";

            var list = new List<NurseOption>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new NurseOption
                        {
                            NurseId = Convert.ToInt32(r["nurse_id"]),
                            NurseName = Str(r, "nurse_name")
                        });
                    }
                }
            }

            return list;
        }

        // ===== I-record ang pagbigay =====

        public void GiveMedication(GiveMedicationInput input)
        {
            const string sql = @"
                INSERT INTO medication_administrations
                    (admission_medicine_id, nurse_id, administered_datetime)
                VALUES
                    (@admission_medicine_id, @nurse_id, @administered_datetime);";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@admission_medicine_id", SqlDbType.Int).Value = input.AdmissionMedicineId;
                cmd.Parameters.Add("@nurse_id", SqlDbType.Int).Value = input.NurseId;
                cmd.Parameters.Add("@administered_datetime", SqlDbType.DateTime).Value = input.AdministeredDateTime;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static string Str(SqlDataReader r, string col)
            => r[col] == DBNull.Value ? "" : r[col].ToString().Trim();
    }
}