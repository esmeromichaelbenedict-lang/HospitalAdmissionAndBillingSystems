using System;
using Microsoft.Data.SqlClient;  

namespace HospitalPRAC.BusinessLogic.Repository
{
  
    public class PaymentDischargeRepository
    {

        private readonly string _connectionString = DbConfig.ConnectionString;

        public PaymentDischargeRepository()
        {
        }

        public PaymentDischargeRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Ibinabalik kung na-discharge na ba dati ang admission
        public bool IsDischarged(int admissionId, string dischargedStatus)
        {
            const string sql = @"
SELECT COUNT(*) FROM admissions
WHERE admission_id = @id AND ISNULL(status, '') = @discharged;";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", admissionId);
                cmd.Parameters.AddWithValue("@discharged", dischargedStatus);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // Isang transaction: buksan ang bed + i-discharge ang admission.
        // Ligtas kahit tawagin nang dalawang beses (walang babaguhin kung discharged na).
        // Ibinabalik ang bilang ng admission na na-update (1 = bagong discharge, 0 = discharged na dati).
        public int DischargeAdmission(int admissionId, DateTime dischargedAt,
                                      string dischargedStatus, string openBedStatus)
        {
            const string sqlBed = @"
UPDATE Beds
SET status = @openBed
WHERE bed_id = (SELECT bed_id FROM admissions WHERE admission_id = @id)
  AND EXISTS (SELECT 1 FROM admissions
              WHERE admission_id = @id AND ISNULL(status, '') <> @discharged);";

            const string sqlAdmission = @"
UPDATE admissions
SET status = @discharged,
    discharge_datetime = @at
WHERE admission_id = @id
  AND ISNULL(status, '') <> @discharged;";

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Buksan muna ang bed (habang hindi pa discharged ang admission)
                        using (var cmd = new SqlCommand(sqlBed, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", admissionId);
                            cmd.Parameters.AddWithValue("@discharged", dischargedStatus);
                            cmd.Parameters.AddWithValue("@openBed", openBedStatus);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. I-discharge ang admission
                        int updated;
                        using (var cmd = new SqlCommand(sqlAdmission, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", admissionId);
                            cmd.Parameters.AddWithValue("@discharged", dischargedStatus);
                            cmd.Parameters.AddWithValue("@at", dischargedAt);
                            updated = cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return updated;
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