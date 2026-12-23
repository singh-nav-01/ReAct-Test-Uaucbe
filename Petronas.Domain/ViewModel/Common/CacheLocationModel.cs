using System;

namespace Petronas.Domain.ViewModel.Common
{
    public class CacheLocationModel
    {
        public DateTime LastUpdatedAt { get; set; }
        public LocationMinimumTreeNodeViewModel Result { get; set; }
    }
}
