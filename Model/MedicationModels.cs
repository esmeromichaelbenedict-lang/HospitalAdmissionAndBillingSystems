using System;

namespace HospitalPRAC.Model
{
    // Isang row sa search result: admitted patient + details ng admission niya
    public class AdmittedPatientRecord
    {
        public int AdmissionId { get; set; }
        public int PatientId { get; set; }
        public string FullName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? StoredAge { get; set; }   // Patient.Age, gamit lang kung walang DateOfBirth
        public string Sex { get; set; }
        public string RoomBed { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public string AttendingPhysician { get; set; }
        public string Allergies { get; set; }

        public int? Age
        {
            get
            {
                if (DateOfBirth == null) return StoredAge;
                DateTime birth = DateOfBirth.Value.Date;
                DateTime today = DateTime.Today;
                int age = today.Year - birth.Year;
                if (birth > today.AddYears(-age)) age--;
                return Math.Max(age, 0);
            }
        }
    }

    // Laman ng Medications dropdown
    public class MedicationOption
    {
        public int MedicineId { get; set; }
        public string Category { get; set; }
        public string Name { get; set; }

        // Ito ang lalabas sa dropdown, hal: "Mefenamic Acid 500mg"
        public string DisplayName => Name;

        public override string ToString() => DisplayName;
    }

    // Input galing sa form kapag nag-Add ng medication
    public class MedicationInput
    {
        public int AdmissionId { get; set; }
        public int MedicineId { get; set; }
        public int Quantity { get; set; } = 1;   // pang-billing (admission_medicines.quantity)
        public string Dose { get; set; }
        public string Route { get; set; }
        public string Frequency { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public TimeSpan AdministrationTime { get; set; }
    }
}