using Petronas.Core.Common;
using Petronas.Model;
using System;

namespace Petronas.Data.Infrastructure
{
    public class MdRepository<T> : MdRepositoryBase<T, PetronasDbContext> where T : class, IMdEntityBase
    {
        private readonly IUserIdentity _currentUser;

        public MdRepository(PetronasDbContext dataContext, IUserIdentity currentUser)
            : base(dataContext)
        {
            _currentUser = currentUser;
        }

        protected override Guid CurrentUserId
        {
            get
            {
                if (_currentUser != null)
                    return _currentUser.UserId;

                return Constant.UserId.SystemAdmin;
            }
        }

        protected override string CurrentUserName
        {
            get
            {
                if (_currentUser != null)
                    return _currentUser.UserName;

                return Constant.UserName.SystemAdmin;
            }
        }
    }
}