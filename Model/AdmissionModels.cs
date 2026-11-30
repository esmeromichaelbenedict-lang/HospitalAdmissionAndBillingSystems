namespace HospitalPRAC.Model
{
    public class DoctorItem
    {
        public int DoctorID { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public decimal ConsultationFee { get; set; }

        public override string ToString() => DoctorName;
    }

    public class WardItem
    {
        public int WardID { get; set; }
        public string WardName { get; set; } = string.Empty;

        public override string ToString() => WardName;
    }

    public class NurseItem
    {
        public int NurseID { get; set; }
        public string NurseName { get; set; } = string.Empty;

        public override string ToString() => NurseName;
    }

    public class AdmissionTypeItem
    {
        public int AdmissionTypeID { get; set; }
        public string AdmissionTypeName { get; set; } = string.Empty;

        public override string ToString() => AdmissionTypeName;
    }

    public class ServiceItem
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public override string ToString() => ServiceName;
    }

    public class AdmissionRequest
    {
        public int PatientID { get; set; }

        // Admission Details
        public DateTime AdmissionDateTime { get; set; }
        public string Reason { get; set; } = string.Empty;              // Chief Complaint
        public string AdmittingDiagnosis { get; set; } = string.Empty;
        public AdmissionTypeItem? AdmissionType { get; set; }
        public string PriorityLevel { get; set; } = string.Empty;

        // Assignments
        public WardItem? Ward { get; set; }
        public RoomOption? Room { get; set; }
        public BedOption? Bed { get; set; }
        public NurseItem? Nurse { get; set; }
        public DoctorItem? Doctor { get; set; }                         // Resident
        public DoctorItem? AttendingPhysician { get; set; }

        // Payer
        public string PayerType { get; set; } = string.Empty;
        public string InsuranceCompany { get; set; } = string.Empty;
        public string MemberID { get; set; } = string.Empty;

        public List<ServiceItem> Services { get; set; } = new();
    }
}