using Petronas.Core.Model;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands
{
    public class GetTotalManHoursTabCommand : InsightDashboardBaseCommand
    {
        public GetTotalManHoursTabCommand()
        {
            ChildLocations = new List<LocationModel>();
        }

        public string TabName { get; set; }
        public int Year { get; set; } = DateTime.Now.Year;
        public Guid? BuId { get; set; }
        public Guid? LocationId { get; set; }
        public RootLocationModel CurrentLocation { get; set; }
        public List<LocationModel> ChildLocations { get; set; }
        public String HazardClassification { get; set; }
    }
}
