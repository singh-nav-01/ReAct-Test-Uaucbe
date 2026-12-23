using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.StatisticDashboard
{
    public class HighestReporterViewModel
    {
        public HighestReporterViewModel()
        {
            Items = new List<HighestReporterModel>();
        }

        public int MaxValue { get; set; }
        public string ReporterType { get; set; }
        public List<HighestReporterModel> Items { get; set; }
    }

    public class HighestReporterModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Value { get; set; }
        public string Type { get; set; }

        public Guid? ReporterId { get; set; }
    }
}
