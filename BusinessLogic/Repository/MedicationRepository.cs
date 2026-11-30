using HospitalPRAC.Model;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public class MedicationRepository
    {
        // PALITAN: gamitin ang parehong connection string na gamit ng PatientRepository ninyo
        private readonly string _connectionString = DbConfig.ConnectionString;

        // ===== Search admitted (hindi pa discharged) patients =====

        public List<AdmittedPatientRecord> SearchAdmittedPatients(string keyword)
        {
            const string sql = @"
                SELECT  a.admission_id,
                        p.PatientID,
                        p.FullName,
                        p.LastName, p.FirstName, p.MiddleName, p.Suffix,
                        p.DateOfBirth,
                        p.Age,
                        p.Sex,
                        p.Allergies,
                        r.room_number,
                        b.bed_number,
                        COALESCE(a.admission_date, a.admission_datetime) AS admit_date,
                        d.doctor_name
                FROM admissions a
                INNER JOIN Patient p ON p.PatientID = a.PatientID
                LEFT JOIN rooms   r ON r.room_id   = a.room_id
                LEFT JOIN Beds    b ON b.bed_id    = a.bed_id
                LEFT JOIN doctors d ON d.doctor_id = COALESCE(a.attending_physician_id, a.doctor_id)
                WHERE a.discharge_datetime IS NULL
                  AND (   @kw = ''
                       OR p.LastName  LIKE @like
                       OR p.FirstName LIKE @like
                       OR p.FullName  LIKE @like
                       OR CAST(a.admission_id AS VARCHAR(20)) = @kw
                       OR CAST(p.PatientID    AS VARCHAR(20)) = @kw )
                ORDER BY admit_date DESC;";

            var list = new List<AdmittedPatientRecord>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@kw", SqlDbType.VarChar, 100).Value = keyword ?? "";
                cmd.Parameters.Add("@like", SqlDbType.VarChar, 110).Value = "%" + (keyword ?? "") + "%";

                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new AdmittedPatientRecord
                        {
                            AdmissionId = Convert.ToInt32(r["admission_id"]),
                            PatientId = Convert.ToInt32(r["PatientID"]),
                            FullName = BuildFullName(r),
                            DateOfBirth = Date(r, "DateOfBirth"),
                            StoredAge = r["Age"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["Age"]),
                            Sex = Str(r, "Sex"),
                            Allergies = Str(r, "Allergies"),
                            RoomBed = BuildRoomBed(Str(r, "room_number"), Str(r, "bed_number")),
                            AdmissionDate = Date(r, "admit_date"),
                            AttendingPhysician = Str(r, "doctor_name")
                        });
                    }
                }
            }

            return list;
        }

        // ===== Medicines dropdown =====

        public List<MedicationOption> GetMedicines()
        {
            const string sql = @"
                SELECT medicine_id, category, medicine_name
                FROM Medicines
                WHERE category <> 'SyringeIVCannula'   -- supplies, hindi gamot
                ORDER BY medicine_name;";

            var list = new List<MedicationOption>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new MedicationOption
                        {
                            MedicineId = Convert.ToInt32(r["medicine_id"]),
                            Category = Str(r, "category"),
                            Name = Str(r, "medicine_name")
                        });
                    }
                }
            }

            return list;
        }

        // ===== Add medication =====
        // unit_price ay kinukuha diretso sa Medicines.price para tama ang billing

        public void AddMedication(MedicationInput input)
        {
            const string sql = @"
                INSERT INTO admission_medicines
                    (admission_id, medicine_id, quantity, unit_price, date_added,
                     dose, route, frequency, start_date, end_date, administration_time)
                SELECT
                     @admission_id, m.medicine_id, @quantity, m.price, GETDATE(),
                     @dose, @route, @frequency, @start_date, @end_date, @administration_time
                FROM Medicines m
                WHERE m.medicine_id = @medicine_id;";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@admission_id", SqlDbType.Int).Value = input.AdmissionId;
                cmd.Parameters.Add("@medicine_id", SqlDbType.Int).Value = input.MedicineId;
                cmd.Parameters.Add("@quantity", SqlDbType.Int).Value = input.Quantity;
                cmd.Parameters.Add("@dose", SqlDbType.NVarChar, 50).Value = input.Dose;
                cmd.Parameters.Add("@route", SqlDbType.NVarChar, 50).Value = input.Route;
                cmd.Parameters.Add("@frequency", SqlDbType.NVarChar, 50).Value = input.Frequency;
                cmd.Parameters.Add("@start_date", SqlDbType.Date).Value = input.StartDate;
                cmd.Parameters.Add("@end_date", SqlDbType.Date).Value = input.EndDate;
                cmd.Parameters.Add("@administration_time", SqlDbType.Time).Value = input.AdministrationTime;

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                    throw new InvalidOperationException("Medicine not found.");
            }
        }

        // ===== Helpers =====

        private static string Str(SqlDataReader r, string col)
            => r[col] == DBNull.Value ? "" : r[col].ToString().Trim();

        private static DateTime? Date(SqlDataReader r, string col)
            => r[col] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(r[col]);

        private static string BuildFullName(SqlDataReader r)
        {
            string last = Str(r, "LastName");
            string first = Str(r, "FirstName");
            string middle = Str(r, "MiddleName");
            string suffix = Str(r, "Suffix");

            // Hal: "Dela Cruz, Juan Santos Jr."
            if (last != "" || first != "")
            {
                string name = last != "" && first != "" ? $"{last}, {first}" : last + first;
                if (middle != "") name += " " + middle;
                if (suffix != "") name += " " + suffix;
                return name;
            }

            // Para sa lumang records na FullName lang ang laman
            string full = Str(r, "FullName");
            if (full != "") return full;

            return "Unknown (Unconscious)";
        }

        private static string BuildRoomBed(string room, string bed)
        {
            if (room == "" && bed == "") return "";
            if (bed == "") return "Room " + room;
            if (room == "") return "Bed " + bed;
            return $"Room {room} / Bed {bed}";
        }
    }
}