using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel
{
    public class NearRepeatDuplicateTabViewModel
    {
        public NearRepeatDuplicateTabViewModel()
        {
            ObservationLocations = new List<ObservationLocationModel>();
        }
        public Guid? BuId { get; set; }
        public Guid? OpuId { get; set; }

        public string Organization { get; set; }
        public int Count { get; set; }
        public List<ObservationLocationModel> ObservationLocations { get; set; }
    }

}
