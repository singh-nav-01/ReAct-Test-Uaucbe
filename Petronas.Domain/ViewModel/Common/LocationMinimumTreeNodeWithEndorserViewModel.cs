using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Common
{
    public class LocationMinimumTreeNodeWithEndorserViewModel
    {
        public Guid MDEnterpriseId { get; set; }
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
        public string Name { get; set; }
        public List<LocationMinimumTreeNodeWithEndorserViewModel> Children { get; set; }

        public List<LocationEndorserViewModel> Endorsers { get; set; }

        public List<LocationEndorserViewModel> ResumptionAuthorities { get; set; }
    }
}
