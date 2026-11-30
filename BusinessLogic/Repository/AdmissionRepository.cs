using HospitalPRAC.Model;
using Microsoft.Data.SqlClient;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public interface IAdmissionRepository
    {
        List<DoctorItem> GetDoctors();
        List<DoctorItem> GetDoctors(string? doctorType);
        List<WardItem> GetWards();
        List<string> GetRoomTypesInWard(int wardId);
        HashSet<int> GetRoomIdsInWard(int wardId);
        List<NurseItem> GetNurses(int wardId);
        List<AdmissionTypeItem> GetAdmissionTypes();
        List<ServiceItem> GetServices();
        bool IsPatientAdmitted(int patientId);
        int AdmitPatient(AdmissionRequest request);
    }

    /// <summary>Data access only: SQL in, models out. No validation here.</summary>
    public class AdmissionRepository : IAdmissionRepository
    {
        private readonly string _connectionString;

        public AdmissionRepository() : this(DbConfig.ConnectionString) { }

        public AdmissionRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // ---------- DOCTORS ----------

        public List<DoctorItem> GetDoctors() => GetDoctors(null);

        // doctorType: "Resident", "Attending", o null para lahat
        public List<DoctorItem> GetDoctors(string? doctorType)
        {
            string query = "SELECT doctor_id, doctor_name, consultation_fee FROM doctors";
            if (doctorType != null)
                query += " WHERE doctor_type = @type";
            query += " ORDER BY doctor_name";

            var list = new List<DoctorItem>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            if (doctorType != null)
                cmd.Parameters.AddWithValue("@type", doctorType);

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new DoctorItem
                {
                    DoctorID = Convert.ToInt32(reader["doctor_id"]),
                    DoctorName = reader["doctor_name"].ToString() ?? string.Empty,
                    ConsultationFee = Convert.ToDecimal(reader["consultation_fee"])
                });
            }
            return list;
        }

        // ---------- WARDS ----------

        public List<WardItem> GetWards()
        {
            const string query = "SELECT ward_id, ward_name FROM wards ORDER BY ward_id";
            var list = new List<WardItem>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new WardItem
                {
                    WardID = Convert.ToInt32(reader["ward_id"]),
                    WardName = reader["ward_name"].ToString() ?? string.Empty
                });
            }
            return list;
        }

        public List<string> GetRoomTypesInWard(int wardId)
        {
            const string query = @"SELECT DISTINCT room_type FROM rooms
                                   WHERE ward_id = @ward ORDER BY room_type";
            var list = new List<string>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ward", wardId);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(reader["room_type"].ToString()?.Trim() ?? string.Empty);

            return list;
        }

        public HashSet<int> GetRoomIdsInWard(int wardId)
        {
            const string query = "SELECT room_id FROM rooms WHERE ward_id = @ward";
            var ids = new HashSet<int>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ward", wardId);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                ids.Add(Convert.ToInt32(reader["room_id"]));

            return ids;
        }

        // ---------- NURSES ----------

        public List<NurseItem> GetNurses(int wardId)
        {
            const string query = @"SELECT nurse_id, nurse_name FROM nurses
                                   WHERE ward_id = @ward AND is_active = 1
                                   ORDER BY nurse_name";
            var list = new List<NurseItem>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ward", wardId);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new NurseItem
                {
                    NurseID = Convert.ToInt32(reader["nurse_id"]),
                    NurseName = reader["nurse_name"].ToString() ?? string.Empty
                });
            }
            return list;
        }

        // ---------- OTHER LOOKUPS ----------

        public List<AdmissionTypeItem> GetAdmissionTypes()
        {
            const string query = @"SELECT admission_type_id, admission_type_name
                                   FROM admission_types ORDER BY admission_type_id";
            var list = new List<AdmissionTypeItem>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new AdmissionTypeItem
                {
                    AdmissionTypeID = Convert.ToInt32(reader["admission_type_id"]),
                    AdmissionTypeName = reader["admission_type_name"].ToString() ?? string.Empty
                });
            }
            return list;
        }

        public List<ServiceItem> GetServices()
        {
            const string query = @"SELECT ServiceID, ServiceName, Price
                                   FROM Services ORDER BY ServiceName";
            var list = new List<ServiceItem>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ServiceItem
                {
                    ServiceID = Convert.ToInt32(reader["ServiceID"]),
                    ServiceName = reader["ServiceName"].ToString() ?? string.Empty,
                    Price = Convert.ToDecimal(reader["Price"])
                });
            }
            return list;
        }

        // ---------- CHECK ----------

        public bool IsPatientAdmitted(int patientId)
        {
            const string query = @"SELECT COUNT(*) FROM admissions
                                   WHERE PatientID = @pid AND status = 'Admitted'";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@pid", patientId);
            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        // ---------- ADMIT (existing patient) ----------

        public int AdmitPatient(AdmissionRequest request)
        {
            const string reserveBed = @"
                UPDATE dbo.Beds SET status = 'Occupied'
                WHERE bed_id = @bed AND ISNULL(status, 'Available') = 'Available'";

            const string insertAdmission = @"
                INSERT INTO admissions
                    (PatientID, admission_datetime, admission_date, reason_for_admission,
                     admitting_diagnosis, admission_type_id, priority_level, ward_id,
                     doctor_id, attending_physician_id, nurse_id, room_id, bed_id,
                     payer_type, insurance_company, member_id, status)
                VALUES
                    (@pid, @date, @dateOnly, @reason,
                     @diagnosis, @type, @priority, @ward,
                     @doctor, @attending, @nurse, @room, @bed,
                     @payer, @insurance, @member, 'Admitted');
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            const string insertService = @"
                INSERT INTO admission_services (admission_id, ServiceID, Price)
                VALUES (@aid, @sid, @price)";

            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var tx = conn.BeginTransaction();

            try
            {
                int bedId = request.Bed!.BedID;

                // 1. Reserve the bed first (fails if someone else took it).
                using (var cmd = new SqlCommand(reserveBed, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@bed", bedId);
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("That bed is no longer available.");
                }

                // 2. Create the admission.
                int admissionId;
                using (var cmd = new SqlCommand(insertAdmission, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@pid", request.PatientID);
                    cmd.Parameters.AddWithValue("@date", request.AdmissionDateTime);
                    cmd.Parameters.AddWithValue("@dateOnly", request.AdmissionDateTime.Date);
                    cmd.Parameters.AddWithValue("@reason", request.Reason);
                    cmd.Parameters.AddWithValue("@diagnosis", DbValue(request.AdmittingDiagnosis));
                    cmd.Parameters.AddWithValue("@type", request.AdmissionType!.AdmissionTypeID);
                    cmd.Parameters.AddWithValue("@priority", DbValue(request.PriorityLevel));
                    cmd.Parameters.AddWithValue("@ward",
                        request.Ward != null ? request.Ward.WardID : DBNull.Value);
                    cmd.Parameters.AddWithValue("@doctor", request.Doctor!.DoctorID);
                    cmd.Parameters.AddWithValue("@attending",
                        request.AttendingPhysician != null ? request.AttendingPhysician.DoctorID : DBNull.Value);
                    cmd.Parameters.AddWithValue("@nurse",
                        request.Nurse != null ? request.Nurse.NurseID : DBNull.Value);
                    cmd.Parameters.AddWithValue("@room", request.Room!.RoomID);
                    cmd.Parameters.AddWithValue("@bed", bedId);
                    cmd.Parameters.AddWithValue("@payer", DbValue(request.PayerType));
                    cmd.Parameters.AddWithValue("@insurance", DbValue(request.InsuranceCompany));
                    cmd.Parameters.AddWithValue("@member", DbValue(request.MemberID));
                    admissionId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // 3. Save the chosen services with their prices.
                foreach (ServiceItem service in request.Services)
                {
                    using var cmd = new SqlCommand(insertService, conn, tx);
                    cmd.Parameters.AddWithValue("@aid", admissionId);
                    cmd.Parameters.AddWithValue("@sid", service.ServiceID);
                    cmd.Parameters.AddWithValue("@price", service.Price);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return admissionId;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        private static object DbValue(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
        }
    }
}