using Petronas.Core.ViewModel;
using System;

namespace Petronas.Domain.ViewModel
{
    public class UpdateUserProfileViewModel : BaseUpdateMasterDataViewModel
    {
        public string CredentialSource { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }
}
