using HospitalPRAC.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public class NursingNoteRepository
    {
        // PALITAN: parehong connection string na gamit ng NurseMedicationRepository mo
        private readonly string _connectionString = DbConfig.ConnectionString;

        // ===== Notes ng isang admission sa napiling araw =====

        public List<NursingNoteRecord> GetNotes(int admissionId, DateTime date)
        {
            const string sql = @"
                SELECT nn.note_id, nn.note_datetime, nn.focus_problem,
                       nn.data_text, nn.action_text, nn.response_text,
                       nn.status, n.nurse_name
                FROM nursing_notes nn
                LEFT JOIN nurses n ON n.nurse_id = nn.nurse_id
                WHERE nn.admission_id = @admission_id
                  AND CAST(nn.note_datetime AS DATE) = @date
                ORDER BY nn.note_datetime DESC;";

            var list = new List<NursingNoteRecord>();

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
                        list.Add(new NursingNoteRecord
                        {
                            NoteId = Convert.ToInt32(r["note_id"]),
                            NoteDateTime = Convert.ToDateTime(r["note_datetime"]),
                            FocusProblem = Str(r, "focus_problem"),
                            Data = Str(r, "data_text"),
                            Action = Str(r, "action_text"),
                            Response = Str(r, "response_text"),
                            Status = Str(r, "status"),
                            NurseName = Str(r, "nurse_name")
                        });
                    }
                }
            }

            return list;
        }

        // ===== Nurse dropdown =====

        public List<NurseOption> GetActiveNurses()
        {
            const string sql = "SELECT nurse_id, nurse_name FROM nurses WHERE is_active = 1 ORDER BY nurse_name;";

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

        // ===== I-save ang note =====

        public void AddNote(NursingNoteInput input)
        {
            const string sql = @"
                INSERT INTO nursing_notes
                    (admission_id, nurse_id, note_datetime, focus_problem,
                     data_text, action_text, response_text, status)
                VALUES
                    (@admission_id, @nurse_id, @note_datetime, @focus_problem,
                     @data_text, @action_text, @response_text, @status);";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@admission_id", SqlDbType.Int).Value = input.AdmissionId;
                cmd.Parameters.Add("@nurse_id", SqlDbType.Int).Value = input.NurseId;
                cmd.Parameters.Add("@note_datetime", SqlDbType.DateTime).Value = input.NoteDateTime;
                cmd.Parameters.Add("@focus_problem", SqlDbType.NVarChar, 255).Value = DbText(input.FocusProblem);
                cmd.Parameters.Add("@data_text", SqlDbType.NVarChar, -1).Value = DbText(input.Data);
                cmd.Parameters.Add("@action_text", SqlDbType.NVarChar, -1).Value = DbText(input.Action);
                cmd.Parameters.Add("@response_text", SqlDbType.NVarChar, -1).Value = DbText(input.Response);
                cmd.Parameters.Add("@status", SqlDbType.NVarChar, 50).Value = DbText(input.Status);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ===== Helpers =====

        private static string Str(SqlDataReader r, string col)
            => r[col] == DBNull.Value ? "" : r[col].ToString().Trim();

        // Blank = NULL sa database
        private static object DbText(string s)
            => string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();
    }
}