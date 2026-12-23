using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class CreateActionItemActionVerifierHandler : BaseHandler, ICommandHandler<CreateActionItemActionVerifierCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;

        public CreateActionItemActionVerifierHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager, PetronasUserManager userManager,
            PetronasRoleManager roleManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public bool Execute(CreateActionItemActionVerifierCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(CreateActionItemActionVerifierCommand request)
        {
            var user = await UserHelper.GetOrCreateUserAd(unitOfWork, _signInManager, request.UserId, request.UserName,
              request.DisplayName, request.Email, request.FirstName, request.LastName);

            var isActionItemActionVerifier = await unitOfWork.ActionVerifierRepository.GetQuery()
                .AnyAsync(x => x.ActionItemId == request.ActionItemId && x.UserId == user.Id);

            var isInRole = await _userManager.IsInRoleAsync(user.Id, Constant.UserRole.UAUCActionVerifier);

            if (!isInRole)
            {
                await UserHelper.AddUserRole(unitOfWork, user.Id, Constant.UserRole.UAUCActionVerifier);
            }

            if (!isActionItemActionVerifier)
            {
                var username = UserHelper.UserNameWithoutDomain(user.UserName);

                unitOfWork.ActionVerifierRepository.Add(new ActionVerifier
                {
                    UserId = user.Id,
                    ActionItemId = request.ActionItemId,
                    UserName = username,
                    DepartmentId = request.DepartmentId
                });

                var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.ReportId);
                await UserHelper.AddEnterpriseUserMapping(unitOfWork, user.Id, uaucReport.MDEnterpriseId);
                await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCActionVerifier, user.Id, uaucReport.MDEnterpriseId);
                UaucFunctionHelper.UpdateUserDepartment(unitOfWork, user.Id, request.DepartmentId, uaucReport.MDEnterpriseId);
            }

            await unitOfWork.SaveChangesAsync();

            return true;


        }
    }
}
