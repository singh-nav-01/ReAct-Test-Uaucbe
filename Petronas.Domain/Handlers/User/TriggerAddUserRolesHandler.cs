using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using Petronas.Domain.Helpers;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class TriggerAddUserRolesHandler : BaseHandler, ICommandHandler<TriggerAddUserRolesCommand, int>
    {
        private readonly PetronasUserManager _userManager;
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        public TriggerAddUserRolesHandler(IComponentContext componentContext, IPetronasHistoryTrackingUnitOfWork unitOfWork, PetronasUserManager userManager,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<int> ExecuteAsync(TriggerAddUserRolesCommand request)
        {
            var userNotRoles = unitOfWork.UserRepository.GetQuery(true)
                .Where(c => !c.Roles.Any()).ToList();
            int i = 0;

            foreach (var user in userNotRoles)
            {
                await UserHelper.AddUserRole(unitOfWork, user.Id, Constant.UserRole.UAUCReporter);

                if (user.MDEnterpriseUserMappings.Any())
                {
                    foreach (var opu in user.MDEnterpriseUserMappings)
                    {
                        await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCReporter, user.Id, opu.MDEnterpriseId);
                    }
                }

                i++;
            }

            unitOfWork.SaveChanges();

            return i;
        }
    }
}
