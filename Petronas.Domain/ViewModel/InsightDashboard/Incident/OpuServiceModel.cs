using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel
{
    public class OpuServiceModel
    {
        public IEnumerable<LocationsServiceModel> LocationList { get; set; }
        public int OPUSK { get; set; }
        public Guid OPUId { get; set; }
        public string Name { get; set; }
        public string AcronymName { get; set; }
        public string Description { get; set; }
        public Guid EnterpriseParentId { get; set; }
        public Guid EnterpriseTypeId { get; set; }
        public Guid CountryId { get; set; }
        public bool? IsPerformanceReportRequired { get; set; }
        public bool? IsDomestic { get; set; }
        public string ColorCode { get; set; }
        public bool? IsRoleByLocation { get; set; }
    }
}
