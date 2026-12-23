using Petronas.Domain.ViewModel.MasterData;
using System;

namespace Petronas.Domain.ViewModel.UAUC
{
    public class UaucOtherObserverViewModel : MasterDataBaseViewModel
    {
        public string UserName { get; set; }
        public Guid? UserId { get; set; }
        public int No { get; set; }
        public string IsRegisterUser { get; set; }
        public string DepartmentName { get; set; }
    }
}
