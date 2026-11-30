using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;   // CHECK: o System.Data.SqlClient
using Model;

namespace BusinessLogic.Repository   // CHECK
{
    public class ServiceRepository
    {
        private readonly string _connectionString;

        public ServiceRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<ServicePatientModel> SearchPatients(string keyword)
        {
            // Mga hindi pa discharged lang ang lalabas
            const string sql = @"
                SELECT * FROM (
                    SELECT a.admission_id AS AdmissionId,
                           COALESCE(NULLIF(p.FullName, ''),
                                    CONCAT(p.FirstName, ' ', p.LastName)) AS FullName,
                           p.Sex,
                           p.DateOfBirth AS BirthDate,
                           r.room_number + ' / ' + CAST(b.bed_number AS varchar(10)) AS RoomBed,
                           COALESCE(a.admission_datetime, a.admission_date) AS AdmissionDate,
                           d.doctor_name AS Physician,
                           p.Allergies
                    FROM dbo.admissions a
                    INNER JOIN dbo.Patient p ON p.PatientID = a.PatientID
                    LEFT JOIN dbo.rooms r    ON r.room_id = a.room_id
                    LEFT JOIN dbo.Beds b     ON b.bed_id = a.bed_id
                    LEFT JOIN dbo.doctors d  ON d.doctor_id =
                              COALESCE(a.attending_physician_id, a.doctor_id)
                    WHERE a.discharge_datetime IS NULL
                ) AS x
                WHERE x.FullName LIKE '%' + @Keyword + '%'
                   OR CAST(x.AdmissionId AS varchar(20)) LIKE '%' + @Keyword + '%'
                ORDER BY x.FullName";

            var list = new List<ServicePatientModel>();
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 100).Value = keyword;
            con.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ServicePatientModel
                {
                    AdmissionId = Convert.ToInt32(r["AdmissionId"]),
                    FullName = r["FullName"] as string,
                    Sex = r["Sex"] as string,
                    BirthDate = r["BirthDate"] as DateTime?,
                    RoomBed = r["RoomBed"] as string,
                    AdmissionDate = r["AdmissionDate"] as DateTime?,
                    Physician = r["Physician"] as string,
                    Allergies = r["Allergies"] as string
                });
            }
            return list;
        }

        public List<ServiceModel> GetServices(string category)
        {
            const string sql = @"SELECT ServiceID, ServiceName FROM dbo.Services
                WHERE Category = @Category ORDER BY ServiceName";

            var list = new List<ServiceModel>();
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.Add("@Category", SqlDbType.VarChar, 30).Value = category;
            con.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new ServiceModel
                {
                    ServiceId = Convert.ToInt32(r["ServiceID"]),
                    ServiceName = r["ServiceName"] as string
                });
            }
            return list;
        }

        public void AddServices(int admissionId, List<int> serviceIds)
        {
            const string sql = @"
                INSERT INTO dbo.admission_services (admission_id, ServiceID, price)
                SELECT @AdmissionId, ServiceID, Price FROM dbo.Services
                WHERE ServiceID = @ServiceId";

            using var con = new SqlConnection(_connectionString);
            con.Open();
            using var tx = con.BeginTransaction();
            foreach (int id in serviceIds)
            {
                using var cmd = new SqlCommand(sql, con, tx);
                cmd.Parameters.Add("@AdmissionId", SqlDbType.Int).Value = admissionId;
                cmd.Parameters.Add("@ServiceId", SqlDbType.Int).Value = id;
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Service not found.");
            }
            tx.Commit();
        }
    }
}