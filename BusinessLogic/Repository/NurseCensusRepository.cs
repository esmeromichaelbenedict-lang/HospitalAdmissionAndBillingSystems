using System;
using System.Collections.Generic;
using System.Data;
using HospitalPRAC.Model;
using Microsoft.Data.SqlClient;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public class NurseCensusRepository : INurseCensusRepository
    {
        private const string SelectAdmissions = @"
            SELECT
                a.admission_id,
                a.admission_datetime,
                a.admitting_diagnosis,
                a.reason_for_admission,
                a.status,
                p.FullName,
                p.Age,
                p.Sex,
                p.DateOfBirth,
                p.ContactNumber,
                p.Address,
                r.room_number,
                b.bed_number,
                d.doctor_name
            FROM dbo.admissions a
            INNER JOIN dbo.Patient p ON p.PatientID = a.PatientID
            LEFT JOIN dbo.rooms r ON r.room_id = a.room_id
            LEFT JOIN dbo.Beds b ON b.bed_id = a.bed_id
            LEFT JOIN dbo.doctors d ON d.doctor_id = a.attending_physician_id";

        // LIST: naka-filter ayon sa search, ward at status
        // wardId = 0 ay lahat ng ward; status = "" ay lahat ng status
        public List<NurseCensusItem> GetCensus(string search, int wardId, string status)
        {
            const string sql = SelectAdmissions + @"
                WHERE (@status = '' OR a.status = @status)
                  AND (@wardId = 0 OR COALESCE(a.ward_id, r.ward_id) = @wardId)
                  AND (@search = '' OR p.FullName LIKE '%' + @search + '%')
                ORDER BY r.room_number, b.bed_number;";

            var list = new List<NurseCensusItem>();

            using var conn = new SqlConnection(DbConfig.ConnectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@search", SqlDbType.NVarChar, 100).Value = search;
            cmd.Parameters.Add("@wardId", SqlDbType.Int).Value = wardId;
            cmd.Parameters.Add("@status", SqlDbType.NVarChar, 20).Value = status;

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new NurseCensusItem
                {
                    AdmissionID = Convert.ToInt32(reader["admission_id"]),
                    Room = Read(reader, "room_number"),
                    Bed = Read(reader, "bed_number"),
                    PatientName = ReadName(reader),
                    AgeSex = Pair(Read(reader, "Age"), Read(reader, "Sex")),
                    Diagnosis = Read(reader, "admitting_diagnosis"),
                    AttendingPhysician = Read(reader, "doctor_name"),
                    Status = Read(reader, "status")
                });
            }

            return list;
        }

        // WARDS: para sa filter
        public List<CensusWardOption> GetWards()
        {
            const string sql = @"
                SELECT ward_id, ward_name
                FROM dbo.wards
                ORDER BY ward_id;";

            var list = new List<CensusWardOption>();

            using var conn = new SqlConnection(DbConfig.ConnectionString);
            using var cmd = new SqlCommand(sql, conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new CensusWardOption
                {
                    WardID = Convert.ToInt32(reader["ward_id"]),
                    WardName = Read(reader, "ward_name")
                });
            }

            return list;
        }

        // PROFILE: detalye ng isang admission
        public CensusPatientProfile? GetProfile(int admissionId)
        {
            const string sql = SelectAdmissions + @"
                WHERE a.admission_id = @admissionId;";

            using var conn = new SqlConnection(DbConfig.ConnectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@admissionId", SqlDbType.Int).Value = admissionId;

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return new CensusPatientProfile
            {
                AdmissionID = admissionId,
                FullName = ReadName(reader),
                ContactNumber = Read(reader, "ContactNumber"),
                AgeSex = Pair(Read(reader, "Age"), Read(reader, "Sex")),
                Birthdate = reader["DateOfBirth"] as DateTime?,
                Address = Read(reader, "Address"),
                RoomBed = Pair(Read(reader, "room_number"), Read(reader, "bed_number")),
                AdmissionDate = reader["admission_datetime"] as DateTime?,
                AttendingPhysician = Read(reader, "doctor_name"),
                Diagnosis = Read(reader, "admitting_diagnosis"),
                ChiefComplaint = Read(reader, "reason_for_admission"),
                Status = Read(reader, "status")
            };
        }

        // NULL sa database = blangkong text
        private static string Read(SqlDataReader reader, string column)
        {
            return reader[column].ToString() ?? "";
        }

        private static string ReadName(SqlDataReader reader)
        {
            string name = Read(reader, "FullName");
            return name == "" ? "Unknown Patient" : name;
        }

        private static string Pair(string first, string second)
        {
            if (first == "") first = "-";
            if (second == "") second = "-";
            return first + " / " + second;
        }
    }
}