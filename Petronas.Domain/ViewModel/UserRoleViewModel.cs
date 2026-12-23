using Petronas.Core.ViewModel;

namespace Petronas.Domain.ViewModel
{
    public class UserRoleViewModel : BaseUpdateMasterDataViewModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}