using HospitalPRAC.BusinessLogic.Repository;
using HospitalPRAC.Model;
using System;
using System.Collections.Generic;

namespace HospitalPRAC.BusinessLogic.Controller
{
    public class NurseMedicationController
    {
        private readonly NurseMedicationRepository _repo = new NurseMedicationRepository();

        public List<MedicationOrderRecord> GetOrders(int admissionId, DateTime date)
            => _repo.GetOrders(admissionId, date);

        public List<NurseOption> GetActiveNurses()
            => _repo.GetActiveNurses();

        public OperationResult GiveMedication(GiveMedicationInput input)
        {
            if (input == null || input.AdmissionMedicineId <= 0)
                return OperationResult.Fail("Please select a medication.");

            if (input.NurseId <= 0)
                return OperationResult.Fail("Please select a nurse.");

            if (input.AdministeredDateTime > DateTime.Now.AddMinutes(1))
                return OperationResult.Fail("Date/Time cannot be in the future.");

            try
            {
                _repo.GiveMedication(input);
                return OperationResult.Ok("Medication given has been recorded.");
            }
            catch (Exception ex)
            {
                return OperationResult.Fail("Failed to record: " + ex.Message);
            }
        }
    }
}