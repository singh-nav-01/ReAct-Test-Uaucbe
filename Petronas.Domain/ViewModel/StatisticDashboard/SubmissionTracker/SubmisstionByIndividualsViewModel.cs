using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.StatisticDashboard
{
    public class SubmisstionByIndividualsViewModel
    {
        public SubmisstionByIndividualsViewModel()
        {
            Items = new List<SubmisstionByIndividualsModel>();
        }

        public List<SubmisstionByIndividualsModel> Items { get; set; }
    }


    public class SubmisstionByIndividualsModel
    {
        public Guid? ReporterId { get; set; }

        public string Name { get; set; }

        public int Value { get; set; }
        public string ReporterType { get; set; }
    }

}
