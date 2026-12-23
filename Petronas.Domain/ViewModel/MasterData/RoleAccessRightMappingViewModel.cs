using System;

namespace Petronas.Domain.ViewModel.MasterData
{
    public class RoleAccessRightMappingViewModel : MasterDataBaseViewModel
    {
        public Guid RoleId { get; set; }
        public Guid MDAccessRightId { get; set; }
    }
}