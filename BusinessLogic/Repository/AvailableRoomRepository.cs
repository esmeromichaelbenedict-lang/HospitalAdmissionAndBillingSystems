using HospitalPRAC.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public class AvailableRoomRepository : IAvailableRoomRepository
    {
        private readonly string _connectionString = DbConfig.ConnectionString;

        // Mga room na may kahit isang bakanteng bed
        // Occupied ang bed kapag may admission pa na hindi discharged
        public List<AvailableRoomModel> GetAvailableRooms()
        {
            const string sql = @"
                SELECT  r.room_number,
                        COUNT(b.bed_id) AS total_beds,
                        SUM(CASE WHEN o.bed_id IS NULL THEN 0 ELSE 1 END) AS occupied_beds,
                        SUM(CASE WHEN o.bed_id IS NULL THEN 1 ELSE 0 END) AS available_beds,
                        STRING_AGG(
                            CASE WHEN o.bed_id IS NULL
                                 THEN CONVERT(NVARCHAR(MAX), b.bed_number) END, ', ')
                            WITHIN GROUP (ORDER BY b.bed_number) AS available_bed_numbers
                FROM rooms r
                INNER JOIN Beds b ON b.room_id = r.room_id
                LEFT JOIN (
                        SELECT DISTINCT bed_id
                        FROM admissions
                        WHERE discharge_datetime IS NULL
                          AND bed_id IS NOT NULL
                     ) o ON o.bed_id = b.bed_id
                GROUP BY r.room_id, r.room_number
                HAVING SUM(CASE WHEN o.bed_id IS NULL THEN 1 ELSE 0 END) > 0
                ORDER BY r.room_number;";

            var list = new List<AvailableRoomModel>();

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new AvailableRoomModel
                        {
                            RoomNumber = Str(r, "room_number"),
                            TotalBeds = Convert.ToInt32(r["total_beds"]),
                            OccupiedBeds = Convert.ToInt32(r["occupied_beds"]),
                            AvailableBeds = Convert.ToInt32(r["available_beds"]),
                            AvailableBedNumbers = Str(r, "available_bed_numbers")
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