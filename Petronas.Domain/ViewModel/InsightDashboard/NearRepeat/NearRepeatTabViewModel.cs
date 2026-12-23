using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel
{
    public class NearRepeatTabViewModel
    {
        public NearRepeatTabViewModel()
        {
            ObservationLocations = new List<ObservationLocationModel>();
        }

        public Guid? BuId { get; set; }
        public Guid? OpuId { get; set; }

        public string Organization { get; set; }
        public int Count { get; set; }
        public List<ObservationLocationModel> ObservationLocations { get; set; }
    }

    public class ObservationLocationModel
    {
        public Guid? BuId { get; set; }
        public Guid? OpuId { get; set; }

        public string Observation { get; set; }
        public Guid? LocationId { get; set; }
        public string LocationName { get; set; }
        public int Count { get; set; }
    }
}
