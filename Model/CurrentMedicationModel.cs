using System;

namespace HospitalPRAC.Model
{
    public class CurrentMedicationModel
    {
        public string MedicineName { get; set; } = "";
        public string Dose { get; set; } = "";
        public string Frequency { get; set; } = "";
        public TimeSpan? AdministrationTime { get; set; }

        public string TimeText => AdministrationTime.HasValue
            ? DateTime.Today.Add(AdministrationTime.Value).ToString("hh:mm tt")
            : "-";
    }
}