using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class CheckCurrentUserHasRoleAndOpuIdHandler : BaseHandler, ICommandHandler<CheckCurrentUserHasRoleAndOpuIdCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;
        public CheckCurrentUserHasRoleAndOpuIdHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager, PetronasUserManager userManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<bool> ExecuteAsync(CheckCurrentUserHasRoleAndOpuIdCommand request)
        {
            var currentUser = _signInManager.CurrentUser;
            var isInRoleMobileAdministrator = await _userManager.IsInRoleAsync(currentUser.Id, request.RoleName);

            var hasAssignOpu = await unitOfWork.MDEnterpriseUserMappingRepository
                .GetQuery()
                .AnyAsync(c => c.UserId == currentUser.Id && c.MDEnterpriseId == request.OpuId);
            if (isInRoleMobileAdministrator && hasAssignOpu)
            {
                return true;
            }
            return false;
        }
    }
}
