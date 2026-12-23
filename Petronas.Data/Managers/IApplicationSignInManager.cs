using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Petronas.Core.Model;
using Petronas.Model.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Petronas.Data.Managers
{
    public interface IApplicationSignInManager
    {
        bool IsAuthenticated { get; }
        UserInformationClaimModel CurrentUser { get; }
        List<Guid> ListSelectedOpuIds { get; }
        RootLocationModel CurrentLocation { get; }
        List<LocationModel> ChildLocations { get; }
        List<Guid> LocationLeafIds { get; }
        bool IsMisc { get; }
        Guid CurrentUserId { get; }
        string CurrentUserName { get; }
        string AuthenticationType { get; set; }
        UserManager<ApplicationUser, Guid> UserManager { get; set; }
        IAuthenticationManager AuthenticationManager { get; set; }
        Task<ClaimsIdentity> CreateUserIdentityAsync(ApplicationUser user);
        Task SignInAsync(ApplicationUser user, bool isPersistent, bool rememberBrowser);
        Task<bool> SendTwoFactorCodeAsync(string provider);
        Task<bool> HasBeenVerifiedAsync();
        Task<SignInStatus> TwoFactorSignInAsync(string provider, string code, bool isPersistent, bool rememberBrowser);
        Task<SignInStatus> ExternalSignInAsync(ExternalLoginInfo loginInfo, bool isPersistent);
        Task<SignInStatus> PasswordSignInAsync(string userName, string password, bool isPersistent, bool shouldLockout);
        void Dispose();
    }
}
