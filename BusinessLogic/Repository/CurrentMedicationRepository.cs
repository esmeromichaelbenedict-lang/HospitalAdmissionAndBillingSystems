using HospitalPRAC.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public class CurrentMedicationRepository : ICurrentMedicationRepository
    {
        private readonly string _connectionString = DbConfig.ConnectionString;

        // Mga gamot na active ngayong araw ng isang admission (hindi pa discharged)
        public List<CurrentMedicationModel> GetByAdmission(int admissionId)
        {
            const string sql = @"
                SELECT  m.medicine_name,
                        am.dose,
                        am.frequency,
                        am.administration_time
                FROM admission_medicines am
                INNER JOIN admissions a ON a.admission_id = am.admission_id
                INNER JOIN Medicines  m ON m.medicine_id  = am.medicine_id
                WHERE am.admission_id = @admission_id
                  AND a.discharge_datetime IS NULL
                  AND m.category <> 'SyringeIVCannula'   -- supplies, hindi gamot
                  AND (am.start_date IS NULL OR am.start_date <= @today)
                  AND (am.end_date   IS NULL OR am.end_date   >= @today)
                ORDER BY am.administration_time, m.medicine_name;";

            var list = new List<CurrentMedicationModel>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@admission_id", SqlDbType.Int).Value = admissionId;
                cmd.Parameters.Add("@today", SqlDbType.Date).Value = DateTime.Today;

                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new CurrentMedicationModel
                        {
                            MedicineName = Str(r, "medicine_name"),
                            Dose = Str(r, "dose"),
                            Frequency = Str(r, "frequency"),
                            AdministrationTime = r["administration_time"] == DBNull.Value
                                ? (TimeSpan?)null
                                : (TimeSpan)r["administration_time"]
                        });
                    }
                }
            }

            return list;
        }

        private static string Str(SqlDataReader r, string col)
            => Convert.ToString(r[col])?.Trim() ?? "";
    }
}