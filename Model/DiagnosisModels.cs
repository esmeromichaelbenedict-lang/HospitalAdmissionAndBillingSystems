using System;

namespace HospitalPRAC.Model
{
    // Isang row sa search grid + laman ng Personal at Room Information
    public class DiagnosisPatientRecord
    {
        public int AdmissionId { get; set; }
        public int PatientId { get; set; }
        public string FullName { get; set; } = "";
        public int? Age { get; set; }
        public string Sex { get; set; } = "";
        public DateTime? BirthDate { get; set; }
        public string RoomBed { get; set; } = "";
        public DateTime AdmissionDate { get; set; }
        public string AttendingPhysician { get; set; } = "";
        public int? AttendingPhysicianId { get; set; }
        public string Allergies { get; set; } = "";
    }

    // Laman ng Attending Physician combo box
    public class DiagnosisDoctorItem
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = "";
    }

    // Galing sa Diagnosis Information form
    public class DiagnosisInput
    {
        public int AdmissionId { get; set; }
        public string Diagnosis { get; set; } = "";
        public string DiagnosisType { get; set; } = "";
        public int DoctorId { get; set; }
        public string Severity { get; set; } = "";
        public string Notes { get; set; } = "";
    }
}