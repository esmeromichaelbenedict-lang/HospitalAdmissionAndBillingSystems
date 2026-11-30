using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalPRAC.Model
{
    public class NurseDashboardCountsModel
    {
        public int TotalPatients { get; set; }
        public int Admitted { get; set; }
        public int IcuPatients { get; set; }
        public int ErPatients { get; set; }
    }
}