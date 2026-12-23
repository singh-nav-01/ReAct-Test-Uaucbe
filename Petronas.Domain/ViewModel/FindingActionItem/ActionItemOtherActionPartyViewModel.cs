using Petronas.Domain.ViewModel.MasterData;
using System;

namespace Petronas.Domain.ViewModel.FindingActionItem
{
    public class ActionItemOtherActionPartyViewModel : MasterDataBaseViewModel
    {
        public string Email { get; set; }
        public string UserName { get; set; }
        public Guid UserId { get; set; }
        public string DepartmentName { get; set; }
    }
}
