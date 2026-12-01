using System;

namespace HospitalPRAC.Model
{
    public class MedicationDueModel
    {
        public int AdmissionMedicineId { get; set; }
        public string PatientName { get; set; } = "";
        public string RoomBed { get; set; } = "";
        public string MedicineName { get; set; } = "";
        public string Dose { get; set; } = "";
        public string Route { get; set; } = "";
        public string Frequency { get; set; } = "";
        public TimeSpan AdministrationTime { get; set; }

        public bool IsOverdue => AdministrationTime < DateTime.Now.TimeOfDay;
        public string TimeText => DateTime.Today.Add(AdministrationTime).ToString("hh:mm tt");
        public string Status => IsOverdue ? "Overdue" : "Upcoming";
    }
}