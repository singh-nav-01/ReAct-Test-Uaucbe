using Petronas.Core.ViewModel;

namespace Petronas.Domain.ViewModel
{
    public class UpdateUserRoleViewModel : BaseUpdateViewModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string NumberOfUsers { get; set; }
    }
}
