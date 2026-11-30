using System.Collections.Generic;
using HospitalPRAC.BusinessLogic.Repository;
using HospitalPRAC.Model;

namespace HospitalPRAC.BusinessLogic.Controller
{
    public class NurseCensusController
    {
        private readonly INurseCensusRepository _repository = new NurseCensusRepository();

        private const string AllStatus = "All Status";

        public List<NurseCensusItem> GetCensus(string search, int wardId, string status)
        {
            if (status == AllStatus)
                status = "";

            return _repository.GetCensus(search.Trim(), wardId, status);
        }

        public List<CensusWardOption> GetWardFilters()
        {
            var wards = _repository.GetWards();
            wards.Insert(0, new CensusWardOption { WardID = 0, WardName = "All Wards" });
            return wards;
        }

        public string[] GetStatusFilters()
        {
            return new[] { AllStatus, "Admitted", "Discharged" };
        }

        public CensusPatientProfile? GetProfile(int admissionId)
        {
            return _repository.GetProfile(admissionId);
        }
    }
}