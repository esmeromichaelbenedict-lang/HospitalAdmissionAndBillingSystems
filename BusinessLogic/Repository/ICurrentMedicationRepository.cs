using HospitalPRAC.Model;
using System.Collections.Generic;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public interface ICurrentMedicationRepository
    {
        List<CurrentMedicationModel> GetByAdmission(int admissionId);
    }
}