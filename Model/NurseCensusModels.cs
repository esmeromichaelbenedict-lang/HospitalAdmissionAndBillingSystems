using System;
using System.ComponentModel;

namespace HospitalPRAC.Model
{
    // Isang row sa Patient Census list
    public class NurseCensusItem
    {
        [Browsable(false)]
        public int AdmissionID { get; set; }

        public string Room { get; set; } = "";

        public string Bed { get; set; } = "";

        [DisplayName("Patient Name")]
        public string PatientName { get; set; } = "";

        [DisplayName("Age/Sex")]
        public string AgeSex { get; set; } = "";

        public string Diagnosis { get; set; } = "";

        [DisplayName("Attending Physician")]
        public string AttendingPhysician { get; set; } = "";

        public string Status { get; set; } = "";
    }

    // Laman ng "All Wards" filter
    public class CensusWardOption
    {
        public int WardID { get; set; }          // 0 = All Wards
        public string WardName { get; set; } = "";

        public override string ToString() => WardName;
    }

    // Laman ng Patient Profile panel
    public class CensusPatientProfile
    {
        public int AdmissionID { get; set; }
        public string FullName { get; set; } = "";
        public string ContactNumber { get; set; } = "";
        public string AgeSex { get; set; } = "";
        public DateTime? Birthdate { get; set; }
        public string Address { get; set; } = "";
        public string RoomBed { get; set; } = "";
        public DateTime? AdmissionDate { get; set; }
        public string AttendingPhysician { get; set; } = "";
        public string Diagnosis { get; set; } = "";
        public string ChiefComplaint { get; set; } = "";
        public string Status { get; set; } = "";
    }
}