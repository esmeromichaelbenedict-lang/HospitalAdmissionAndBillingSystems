using HospitalPRAC.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public class MedicationDueRepository : IMedicationDueRepository
    {
        private readonly string _connectionString = DbConfig.ConnectionString;

        // Mga gamot na due ngayong araw, hindi pa naibibigay, at hindi pa discharged ang patient
        public List<MedicationDueModel> GetDueToday()
        {
            const string sql = @"
                SELECT  am.admission_medicine_id,
                        COALESCE(
                            NULLIF(LTRIM(RTRIM(CONCAT(
                                NULLIF(p.LastName, '') + ', ',
                                p.FirstName,
                                ' ' + NULLIF(p.MiddleName, ''),
                                ' ' + NULLIF(p.Suffix, '')))), ''),
                            NULLIF(p.FullName, ''),
                            'Unknown (Unconscious)') AS patient_name,
                        r.room_number,
                        b.bed_number,
                        m.medicine_name,
                        am.dose,
                        am.route,
                        am.frequency,
                        am.administration_time
                FROM admission_medicines am
                INNER JOIN admissions a ON a.admission_id = am.admission_id
                INNER JOIN Patient    p ON p.PatientID    = a.PatientID
                INNER JOIN Medicines  m ON m.medicine_id  = am.medicine_id
                LEFT JOIN rooms r ON r.room_id = a.room_id
                LEFT JOIN Beds  b ON b.bed_id  = a.bed_id
                WHERE a.discharge_datetime IS NULL
                  AND am.administration_time IS NOT NULL
                  AND (am.start_date IS NULL OR am.start_date <= @today)
                  AND (am.end_date   IS NULL OR am.end_date   >= @today)
                  AND NOT EXISTS (
                        SELECT 1
                        FROM medication_administrations ma
                        WHERE ma.admission_medicine_id = am.admission_medicine_id
                          AND ma.administered_datetime >= @today
                          AND ma.administered_datetime <  @tomorrow)
                ORDER BY am.administration_time;";

            var list = new List<MedicationDueModel>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@today", SqlDbType.DateTime).Value = DateTime.Today;
                cmd.Parameters.Add("@tomorrow", SqlDbType.DateTime).Value = DateTime.Today.AddDays(1);

                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new MedicationDueModel
                        {
                            AdmissionMedicineId = Convert.ToInt32(r["admission_medicine_id"]),
                            PatientName = Str(r, "patient_name"),
                            RoomBed = BuildRoomBed(Str(r, "room_number"), Str(r, "bed_number")),
                            MedicineName = Str(r, "medicine_name"),
                            Dose = Str(r, "dose"),
                            Route = Str(r, "route"),
                            Frequency = Str(r, "frequency"),
                            AdministrationTime = (TimeSpan)r["administration_time"]
                        });
                    }
                }
            }

            return list;
        }

        private static string Str(SqlDataReader r, string col)
            => Convert.ToString(r[col])?.Trim() ?? "";

        private static string BuildRoomBed(string room, string bed)
        {
            if (room == "" && bed == "") return "";
            if (bed == "") return "Room " + room;
            if (room == "") return "Bed " + bed;
            return $"Room {room} / Bed {bed}";
        }
    }
}