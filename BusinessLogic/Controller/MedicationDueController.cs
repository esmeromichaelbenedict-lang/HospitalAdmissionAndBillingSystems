using HospitalPRAC.BusinessLogic.Repository;
using HospitalPRAC.Model;
using System.Collections.Generic;

namespace HospitalPRAC.BusinessLogic.Controller
{
    public class MedicationDueController
    {
        private readonly IMedicationDueRepository _repository = new MedicationDueRepository();

        public List<MedicationDueModel> GetDueToday()
        {
            return _repository.GetDueToday();
        }
    }
}