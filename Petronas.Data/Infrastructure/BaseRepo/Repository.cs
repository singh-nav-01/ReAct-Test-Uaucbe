using Petronas.Model;
using System;

namespace Petronas.Data.Infrastructure
{
    public class Repository<T> : RepositoryBase<T, PetronasDbContext> where T : class, IEntityBase
    {
        private readonly IUserIdentity _currentUser;

        public Repository(PetronasDbContext dataContext, IUserIdentity currentUser)
            : base(dataContext)
        {
            _currentUser = currentUser;
        }

        protected override Guid CurrentUserId => _currentUser?.UserId ?? Guid.Empty;

        protected override string CurrentUserName => _currentUser.UserName;
    }
}
