using System;

namespace Petronas.Domain.ViewModel.MasterData
{
    public class RoleGroupPropertyViewModel : MasterDataBaseViewModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string RoleName { get; set; }
        public string LocationName { get; set; }
        public Guid? MdLocationId { get; set; }
        public Guid? RoleId { get; set; }
    }
}