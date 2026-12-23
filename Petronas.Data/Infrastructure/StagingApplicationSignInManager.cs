using System.Linq;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Petronasict.Oex.Ales.Data.Entities;
using IdentityServer3.Core.Extensions;
using IdentityServer3.Core;
using Constants = IdentityServer3.Core.Constants;

namespace Petronasict.Oex.Ales.Data.Impl
{
    public class StagingApplicationSignInManager : SignInManager<ApplicationUser, string>, IApplicationSignInManager
    {
        public StagingApplicationSignInManager(AlesUserManager userManager, IAuthenticationManager authenticationManager) : base(userManager, authenticationManager)
        {
        }

        public bool IsAuthenticated => AuthenticationManager.User.Identity.IsAuthenticated;
        public string GetSubjectId() => AuthenticationManager.User.GetSubjectId();

        //current userId is ales userid
        public string CurrentUserId
        {
            get { return AuthenticationManager.User.Claims.SingleOrDefault(c => c.Type == "ales.id")?.Value; }
        }

        //current userName is ales username
        public string CurrentUserName
        {
            get { return AuthenticationManager.User.Claims.SingleOrDefault(c => c.Type == Constants.ClaimTypes.PreferredUserName)?.Value; }
        }
    }
}