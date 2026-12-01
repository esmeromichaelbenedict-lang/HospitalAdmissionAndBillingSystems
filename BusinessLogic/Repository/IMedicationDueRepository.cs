using HospitalPRAC.Model;
using System.Collections.Generic;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public interface IMedicationDueRepository
    {
        List<MedicationDueModel> GetDueToday();
    }
}