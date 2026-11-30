using System.Collections.Generic;
using HospitalPRAC.Model;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public interface INurseCensusRepository
    {
        List<NurseCensusItem> GetCensus(string search, int wardId, string status);

        List<CensusWardOption> GetWards();

        CensusPatientProfile? GetProfile(int admissionId);
    }
}