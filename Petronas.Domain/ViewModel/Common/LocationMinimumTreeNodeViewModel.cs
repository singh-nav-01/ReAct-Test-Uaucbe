using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Common
{
    public class LocationMinimumTreeNodeViewModel
    {
        public Guid MDEnterpriseId { get; set; }
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
        public string Name { get; set; }
        public List<LocationMinimumTreeNodeViewModel> Children { get; set; }
        public bool? IsProcessArea { get; set; }
        public string LocationTypeName { get; set; }
        public bool IsSelectedBatchUpload { get; set; }
        public bool IsSelectedUAUCForm { get; set; }
    }
}
