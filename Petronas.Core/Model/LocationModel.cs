using System;
using System.Collections.Generic;

namespace Petronas.Core.Model
{
    public class RootLocationModel
    {
        public RootLocationModel()
        {
            ChildLocations = new List<LocationModel>();
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ColorCode { get; set; }
        public List<LocationModel> ChildLocations { get; set; }
    }

    public class LocationModel
    {
        public LocationModel()
        {
            LeafLocationIds = new List<Guid>();
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ColorCode { get; set; }
        public List<Guid> LeafLocationIds { get; set; }
    }

    public class OrganizationNodeModel
    {
        public OrganizationNodeModel()
        {
            LeafOpuIds = new List<Guid>();
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ColorCode { get; set; }
        public List<Guid> LeafOpuIds { get; set; }
    }
}