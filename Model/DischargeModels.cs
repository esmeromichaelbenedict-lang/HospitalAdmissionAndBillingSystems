using System;

namespace HospitalPRAC.Model
{
    // Isang discharged patient: row sa grid + laman ng popup
    public class DischargedPatientRecord
    {
        public int AdmissionId { get; set; }
        public int PatientId { get; set; }
        public string FullName { get; set; } = "";
        public int? Age { get; set; }
        public string Sex { get; set; } = "";
        public DateTime? BirthDate { get; set; }
        public string ContactNumber { get; set; } = "";
        public string Address { get; set; } = "";
        public string RoomBed { get; set; } = "";
        public DateTime AdmissionDate { get; set; }
        public DateTime? DischargeDate { get; set; }
        public string AttendingPhysician { get; set; } = "";
        public string Allergies { get; set; } = "";
        public string ChiefComplaint { get; set; } = "";
        public string Status { get; set; } = "";
    }

    // Isang row sa Diagnosis grid ng popup
    public class PatientDiagnosisRecord
    {
        public string Diagnosis { get; set; } = "";
        public string DiagnosisType { get; set; } = "";
        public string Severity { get; set; } = "";
        public string DoctorName { get; set; } = "";
        public string Notes { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}