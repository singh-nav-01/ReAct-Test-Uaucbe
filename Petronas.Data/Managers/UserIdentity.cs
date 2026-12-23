using Petronas.Data.Infrastructure;
using System;

namespace Petronas.Data.Managers
{
    public class UserIdentity : IUserIdentity
    {
        private readonly IApplicationSignInManager _signInManager;

        public UserIdentity(IApplicationSignInManager signInManager)
        {
            _signInManager = signInManager;
        }

        public virtual Guid UserId => _signInManager.CurrentUserId;
        public virtual string UserName => _signInManager.CurrentUserName;
    }
}
