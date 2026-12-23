using Petronas.Domain.ViewModel.UAUC;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.UAUC
{
    public class ExportReportingCommand
    {
        public int ReportName { get; set; }
        public string Title { get; set; }
        public int FromMonth { get; set; }
        public int ToMonth { get; set; }
        public int InYear { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? ObserverCategoryId { get; set; }
        public string Reporter { get; set; }
        public List<Guid> SelectedLocationId { get; set; }
        public List<Guid> LocationId { get; set; }
        //public Guid SelectedLocationId { get; set; }
        public List<Guid> LocationIds { get; set; }
        public string ExportType { get; set; }
        //public List<ReportingViewModel> FilterData { get; set; }
        public List<ReportingByHazardClassificationViewModel> FilterHazardData { get; set; }
        public List<ReportingByLocationViewModel> FilterLocationData { get; set; }
        public List<ReportingByObserverNameViewModel> FilterObserverNameData { get; set; }
        public List<ReportingByHazardChartViewModel> HazardChartData { get; set; }
    }
}
