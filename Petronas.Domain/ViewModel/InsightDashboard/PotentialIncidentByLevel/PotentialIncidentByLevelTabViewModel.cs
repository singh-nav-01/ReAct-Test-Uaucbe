using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel
{
    public class PotentialIncidentByLevelTabViewModel
    {
        public PotentialIncidentByLevelTabViewModel()
        {
            ChildLocationLeafIds = new List<Guid>();
        }

        public Guid? BuId { get; set; }
        public Guid? OpuId { get; set; }
        public Guid? ChildLocationId { get; set; }
        public List<Guid> ChildLocationLeafIds { get; set; }
        public string Organization { get; set; }
        public int Count { get; set; }
    }
}
