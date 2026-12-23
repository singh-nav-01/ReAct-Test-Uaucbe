using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.StatisticDashboard
{
    public class HighestDepartmentReporterRemoteWorkViewModel
    {
        public HighestDepartmentReporterRemoteWorkViewModel()
        {
            Items = new List<HighestDepartmentReporterRemoteWorkModel>();
        }

        public int MaxValue { get; set; }
        public string ReporterType { get; set; }
        public List<HighestDepartmentReporterRemoteWorkModel> Items { get; set; }
    }

    public class HighestDepartmentReporterRemoteWorkModel
    {
        public HighestDepartmentReporterRemoteWorkModel()
        {
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Value { get; set; }
        public string Type { get; set; }
    }
}
