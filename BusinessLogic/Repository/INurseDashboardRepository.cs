using System;
using System.Collections.Generic;
using System.Text;

using HospitalPRAC.Model;

namespace HospitalPRAC.BusinessLogic.Repository
{
    public interface INurseDashboardRepository
    {
        NurseDashboardCountsModel GetCounts();
    }
}