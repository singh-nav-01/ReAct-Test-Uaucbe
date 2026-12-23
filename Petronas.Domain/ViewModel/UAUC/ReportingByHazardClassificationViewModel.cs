using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.UAUC
{
    public class ReportingByHazardClassificationViewModel
    {
        public string Observation { get; set; }
        public string Classification { get; set; }
        public string Reporter { get; set; }
        public string Status { get; set; }
        public DateTime ObservationDate { get; set; }
        public string ChecklistName { get; set; }
    }

    public class ReportingByHazardChartViewModel
    {
        public string Hazard { get; set; }
        public int Total { get; set; }
        public List<string> Labels { get; set; }
        public List<ReportingByHazardChartChecklistStatusModel> Items { get; set; }
    }

    public class ReportingByHazardChartChecklistStatusModel
    {
        public string Name { get; set; }

        public string Color { get; set; }

        public List<int> Data { get; set; }
    }
}
