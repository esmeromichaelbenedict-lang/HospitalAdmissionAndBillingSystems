using System;

namespace Model   // CHECK
{
    public class ServicePatientModel
    {
        public int AdmissionId { get; set; }
        public string FullName { get; set; }
        public string Sex { get; set; }
        public DateTime? BirthDate { get; set; }
        public string RoomBed { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public string Physician { get; set; }
        public string Allergies { get; set; }
    }

    public class ServiceModel
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public override string ToString() => ServiceName;
    }
}