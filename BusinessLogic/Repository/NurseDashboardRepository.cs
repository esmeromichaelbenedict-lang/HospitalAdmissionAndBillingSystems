using HospitalPRAC.Model;
using Microsoft.Data.SqlClient;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public class NurseDashboardRepository : INurseDashboardRepository
    {
        public NurseDashboardCountsModel GetCounts()
        {
            const string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.Patient) AS TotalPatients,
                    COUNT(DISTINCT a.PatientID) AS Admitted,
                    COUNT(DISTINCT CASE WHEN r.room_type = 'ICU' THEN a.PatientID END) AS IcuPatients,
                    COUNT(DISTINCT CASE WHEN r.room_type = 'ER' THEN a.PatientID END) AS ErPatients
                FROM dbo.admissions a
                LEFT JOIN dbo.rooms r ON r.room_id = a.room_id
                WHERE a.status = 'Admitted';";

            using var conn = new SqlConnection(DbConfig.ConnectionString);
            using var cmd = new SqlCommand(sql, conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            var counts = new NurseDashboardCountsModel();

            if (reader.Read())
            {
                counts.TotalPatients = reader.GetInt32(reader.GetOrdinal("TotalPatients"));
                counts.Admitted = reader.GetInt32(reader.GetOrdinal("Admitted"));
                counts.IcuPatients = reader.GetInt32(reader.GetOrdinal("IcuPatients"));
                counts.ErPatients = reader.GetInt32(reader.GetOrdinal("ErPatients"));
            }

            return counts;
        }
    }
}