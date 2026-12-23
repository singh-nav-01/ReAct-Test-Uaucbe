using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.StatisticDashboard
{
    public class HighestDepartmentReporterViewModel
    {
        public HighestDepartmentReporterViewModel()
        {
            Items = new List<HighestDepartmentReporterModel>();
        }

        public int MaxValue { get; set; }
        public string ReporterType { get; set; }
        public List<HighestDepartmentReporterModel> Items { get; set; }
    }

    public class HighestDepartmentReporterModel
    {
        public HighestDepartmentReporterModel()
        {
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Value { get; set; }
        public string Type { get; set; }
    }
}
