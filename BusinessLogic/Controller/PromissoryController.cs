using HospitalPRAC.BusinessLogic.Repository;
using HospitalPRAC.Model;

namespace HospitalPRAC.BusinessLogic.Controller
{
    // Discharge used by the Promissory button.
    // Uses the existing DischargeRepository.
    public class PromissoryController
    {
        private const string DischargedStatus = "Discharged";
        private const string OpenBedStatus = "Available";

        private readonly DischargeRepository _repository =
            new DischargeRepository();

        // Returns null if the patient is not yet discharged.
        public DateTime? GetDischargeDate(int admissionId)
        {
            if (!_repository.IsDischarged(
                    admissionId, DischargedStatus))
                return null;

            DischargedPatientRecord? record = _repository
                .SearchDischargedPatients(admissionId.ToString())
                .FirstOrDefault(p => p.AdmissionId == admissionId);

            return record?.DischargeDate ?? DateTime.Now;
        }

        // Discharges the patient, frees the bed,
        // and returns the discharge date.
        public DateTime Discharge(int admissionId)
        {
            DateTime dischargedAt = DateTime.Now;

            int result = _repository.DischargeAdmission(
                admissionId,
                dischargedAt,
                DischargedStatus,
                OpenBedStatus);

            if (result == 0)
            {
                throw new InvalidOperationException(
                    "The admission was not updated. " +
                    "It may already be discharged.");
            }

            return dischargedAt;
        }
    }
}