using HospitalPRAC.BusinessLogic.Repository;
using HospitalPRAC.Model;

namespace HospitalPRAC.BusinessLogic.Controller
{
    /// <summary>
    /// Business logic for admitting an existing patient: searching patients,
    /// loading the dropdowns, checking the admission details,
    /// and keeping the service list free of duplicates.
    /// </summary>
    public class AdmissionController
    {
        private readonly IAdmissionRepository _admissions;
        private readonly IPatientRepository _patients;
        private readonly IRoomRepository _rooms;

        // Gaano kalayo sa nakaraan pwedeng i-encode ang admission (late encoding)
        public const int MaxAdmissionDaysBack = 7;

        public AdmissionController()
            : this(new AdmissionRepository(), new PatientRepository(), new RoomRepository()) { }

        public AdmissionController(
            IAdmissionRepository admissions,
            IPatientRepository patients,
            IRoomRepository rooms)
        {
            _admissions = admissions;
            _patients = patients;
            _rooms = rooms;
        }

        // ---------- SEARCH ----------

        public List<PatientRecord> SearchPatients(string search)
        {
            return _patients.GetPatients((search ?? string.Empty).Trim());
        }

        // ---------- DROPDOWN DATA ----------

        public List<DoctorItem> GetDoctors() => _admissions.GetDoctors();
        public List<DoctorItem> GetResidents() => _admissions.GetDoctors("Resident");
        public List<DoctorItem> GetAttendingPhysicians() => _admissions.GetDoctors("Attending");
        public List<AdmissionTypeItem> GetAdmissionTypes() => _admissions.GetAdmissionTypes();
        public List<ServiceItem> GetServices() => _admissions.GetServices();
        public List<WardItem> GetWards() => _admissions.GetWards();
        public List<NurseItem> GetNurses(int wardId) => _admissions.GetNurses(wardId);

        public List<string> GetPriorityLevels() => new() { "Low", "Medium", "High", "Critical" };
        public List<string> GetPayerTypes() => new() { "Self-Pay", "PhilHealth", "HMO", "Company" };

        // Room Type -> Room -> Bed (walang ward, para sa ibang form na gumagamit nito)
        public List<string> GetRoomTypes() => _rooms.GetRoomTypes();
        public List<RoomOption> GetRooms(string roomType) => _rooms.GetAvailableRooms(roomType);
        public List<BedOption> GetBeds(int roomId) => _rooms.GetAvailableBeds(roomId);

        // Ward -> Room Type -> Room: mga room lang na nasa napiling ward
        public List<string> GetRoomTypes(int wardId) => _admissions.GetRoomTypesInWard(wardId);

        public List<RoomOption> GetRooms(int wardId, string roomType)
        {
            HashSet<int> roomsInWard = _admissions.GetRoomIdsInWard(wardId);
            return _rooms.GetAvailableRooms(roomType)
                         .Where(r => roomsInWard.Contains(r.RoomID))
                         .ToList();
        }

        // ---------- SERVICES LIST ----------

        /// <summary>Adds a service to the list, unless nothing is chosen or it is already there.</summary>
        public OperationResult AddService(IList<ServiceItem> selected, ServiceItem? service)
        {
            if (service == null)
                return OperationResult.Fail("Please select a service first.");

            if (selected.Any(s => s.ServiceID == service.ServiceID))
                return OperationResult.Fail("This service is already added.");

            selected.Add(service);
            return OperationResult.Ok("Service added.");
        }

        public decimal GetServicesTotal(IEnumerable<ServiceItem> services)
        {
            return services.Sum(s => s.Price);
        }

        // Insurance Company at Member ID: kailangan lang kapag hindi Self-Pay
        public bool NeedsInsuranceDetails(string payerType)
        {
            return !string.IsNullOrWhiteSpace(payerType) && payerType != "Self-Pay";
        }

        // ---------- ADMIT ----------

        public OperationResult AdmitPatient(AdmissionRequest request)
        {
            string? error = Validate(request);
            if (error != null)
                return OperationResult.Fail(error);

            request.Reason = request.Reason.Trim();
            request.AdmittingDiagnosis = request.AdmittingDiagnosis.Trim();

            try
            {
                if (_admissions.IsPatientAdmitted(request.PatientID))
                    return OperationResult.Fail("This patient is already admitted.");

                int admissionId = _admissions.AdmitPatient(request);
                return OperationResult.Ok($"Patient admitted successfully! Admission No. {admissionId}");
            }
            catch (InvalidOperationException ex)
            {
                // e.g. "That bed is no longer available."
                return OperationResult.Fail(ex.Message);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail("Could not admit the patient: " + ex.Message);
            }
        }

        public string? Validate(AdmissionRequest request)
        {
            if (request.PatientID <= 0)
                return "Please select a patient from the list first.";

            if (request.AdmissionDateTime > DateTime.Now.AddMinutes(5))
                return "Admission date and time cannot be in the future.";

            if (request.AdmissionDateTime.Date < DateTime.Today.AddDays(-MaxAdmissionDaysBack))
                return $"Admission date cannot be more than {MaxAdmissionDaysBack} days ago.";

            if (string.IsNullOrWhiteSpace(request.Reason))
                return "Please enter the Chief Complaint.";

            if (request.Reason.Trim().Length > 255)
                return "Chief Complaint must be 255 characters or less.";

            if (request.AdmittingDiagnosis.Trim().Length > 500)
                return "Admitting Diagnosis must be 500 characters or less.";

            if (request.AdmissionType == null)
                return "Please select an Admission Type.";

            if (request.Ward == null)
                return "Please select a Ward.";

            if (request.Room == null || request.Bed == null)
                return "Please select a Room and a Bed.";

            if (request.Doctor == null)
                return "Please select a Resident.";

            if (NeedsInsuranceDetails(request.PayerType) &&
                (string.IsNullOrWhiteSpace(request.InsuranceCompany) || string.IsNullOrWhiteSpace(request.MemberID)))
                return "Please enter the Insurance Company and Member ID.";

            return null;
        }
    }
}