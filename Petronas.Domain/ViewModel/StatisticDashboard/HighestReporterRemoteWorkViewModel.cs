using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.StatisticDashboard
{
    public class HighestReporterRemoteWorkViewModel
    {
        public HighestReporterRemoteWorkViewModel()
        {
            Items = new List<HighestReporterRemoteWorkModel>();
        }

        public int MaxValue { get; set; }
        public string ReporterType { get; set; }
        public List<HighestReporterRemoteWorkModel> Items { get; set; }
    }

    public class HighestReporterRemoteWorkModel
    {
        public HighestReporterRemoteWorkModel()
        {
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Value { get; set; }
        public string Type { get; set; }

        public Guid? ReporterId { get; set; }
    }
}
