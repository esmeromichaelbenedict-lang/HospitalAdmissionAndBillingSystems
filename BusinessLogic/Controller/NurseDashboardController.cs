using HospitalPRAC.BusinessLogic.Repository;
using HospitalPRAC.Model;

namespace HospitalPRAC.BusinessLogic.Controller
{
    public class NurseDashboardController
    {
        private readonly INurseDashboardRepository _repository = new NurseDashboardRepository();

        public NurseDashboardCountsModel GetCounts()
        {
            return _repository.GetCounts();
        }
    }
}