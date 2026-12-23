using System;

namespace Petronas.Data.Infrastructure
{
    public class UserIdentityForBackgroundJob : IUserIdentity
    {
        public virtual Guid UserId => Guid.Empty;
        public virtual string UserName => "job";
    }
}
