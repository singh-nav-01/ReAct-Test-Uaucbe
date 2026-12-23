using Hangfire;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public abstract class BaseHandler
    {
        protected readonly IPetronasUnitOfWork unitOfWork;

        protected readonly PetronasUserManager UserManager;
        protected readonly IUserIdentity CurrentUser;

        protected BaseHandler(IPetronasUnitOfWork unitOfWork = null, IUserIdentity currentUser = null, IBackgroundJobClient bgJob = null)
        {
            this.unitOfWork = unitOfWork;
            CurrentUser = currentUser;
        }

        protected BaseHandler(IPetronasUnitOfWork unitOfWork, PetronasUserManager userManager, IUserIdentity currentUser, IBackgroundJobClient bgJob = null)
        {
            this.unitOfWork = unitOfWork;
            UserManager = userManager;
            CurrentUser = currentUser;
        }

        protected async Task<bool> IsInRoleAsync(string roleName)
        {
            try
            {
                if (UserManager != null)
                {
                    return await UserManager.IsInRoleAsync(CurrentUser.UserId, roleName);
                }
                else
                {
                    return false;
                }
            }
            catch (InvalidOperationException e)
            {
                return false;
            }
        }

        protected Task<bool> IsAdministratorRoleAsync()
        {
            return IsInRoleAsync(Constant.UserRole.SystemAdministrator);
        }
    }
}
