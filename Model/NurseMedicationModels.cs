using System;

namespace HospitalPRAC.Model
{
    // Isang medication order ng patient (row sa dgv)
    public class MedicationOrderRecord
    {
        public int AdmissionMedicineId { get; set; }
        public string MedicineName { get; set; }
        public string Dose { get; set; }
        public string Route { get; set; }
        public string Frequency { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public TimeSpan? AdministrationTime { get; set; }
        public DateTime? LastGiven { get; set; }
        public string LastGivenBy { get; set; }
    }

    // Laman ng Nurse dropdown
    public class NurseOption
    {
        public int NurseId { get; set; }
        public string NurseName { get; set; }

        public override string ToString() => NurseName;
    }

    // Input galing sa popup kapag pinindot ang Give
    public class GiveMedicationInput
    {
        public int AdmissionMedicineId { get; set; }
        public int NurseId { get; set; }
        public DateTime AdministeredDateTime { get; set; }
    }
}