using HospitalPRAC.BusinessLogic.Repository;
using HospitalPRAC.Model;
using System.Collections.Generic;

namespace HospitalPRAC.BusinessLogic.Controller
{
    public class CurrentMedicationController
    {
        private readonly ICurrentMedicationRepository _repository = new CurrentMedicationRepository();

        public List<CurrentMedicationModel> GetByAdmission(int admissionId)
        {
            return _repository.GetByAdmission(admissionId);
        }
    }
}