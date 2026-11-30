using HospitalPRAC.BusinessLogic.Repository;
using HospitalPRAC.Model;
using System;
using System.Collections.Generic;

namespace HospitalPRAC.BusinessLogic.Controller
{
    public class MedicationController
    {
        private readonly MedicationRepository _repo = new MedicationRepository();

        public List<AdmittedPatientRecord> SearchAdmittedPatients(string keyword)
        {
            return _repo.SearchAdmittedPatients((keyword ?? "").Trim());
        }

        public List<MedicationOption> GetMedicines()
        {
            return _repo.GetMedicines();
        }

        public OperationResult AddMedication(MedicationInput input)
        {
            if (input == null || input.AdmissionId <= 0)
                return OperationResult.Fail("Please select a patient first.");

            if (input.MedicineId <= 0)
                return OperationResult.Fail("Please select a medication.");

            if (string.IsNullOrWhiteSpace(input.Dose) ||
                string.IsNullOrWhiteSpace(input.Route) ||
                string.IsNullOrWhiteSpace(input.Frequency))
                return OperationResult.Fail("Please fill in Dose, Route and Frequency.");

            if (input.EndDate.Date < input.StartDate.Date)
                return OperationResult.Fail("End Date cannot be earlier than Start Date.");

            try
            {
                _repo.AddMedication(input);
                return OperationResult.Ok("Medication added successfully.");
            }
            catch (Exception ex)
            {
                return OperationResult.Fail("Failed to add medication: " + ex.Message);
            }
        }
    }
}