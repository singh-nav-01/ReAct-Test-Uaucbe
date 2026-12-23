using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel
{
    public class LocationsServiceModel
    {
        public IEnumerable<IncidentServiceModel> IncidentList { get; set; }
        public int LocationSK { get; set; }
        public Guid LocationId { get; set; }
        public string Name { get; set; }
        public string AcronymName { get; set; }
        public string Description { get; set; }
        public bool? IsOnShore { get; set; }
        public bool? IsPerformanceReportRequired { get; set; }
        public Guid IntegratedLocationId { get; set; }
        public Guid LocationParentId { get; set; }
        public Guid LocationTypeId { get; set; }
        public Guid MDEnterpriseId { get; set; }
        public string ImsComcenEmails { get; set; }
    }
}
