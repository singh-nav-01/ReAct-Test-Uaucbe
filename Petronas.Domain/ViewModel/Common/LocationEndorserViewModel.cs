using System;

namespace Petronas.Domain.ViewModel.Common
{
    public class LocationEndorserViewModel
    {
        public string Id
        {
            get { return IdGuid.HasValue ? IdGuid.ToString() : string.Empty; }
        }

        public string Name { get; set; }

        public Guid? IdGuid { get; set; }
    }
}
