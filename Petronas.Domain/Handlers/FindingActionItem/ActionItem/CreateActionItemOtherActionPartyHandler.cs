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
    public class CreateActionItemOtherActionPartyHandler : BaseHandler, ICommandHandler<CreateActionItemOtherActionPartyCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;

        public CreateActionItemOtherActionPartyHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager, PetronasUserManager userManager,
            PetronasRoleManager roleManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public bool Execute(CreateActionItemOtherActionPartyCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(CreateActionItemOtherActionPartyCommand request)
        {
            var user = await UserHelper.GetOrCreateUserAd(unitOfWork, _signInManager, request.UserId, request.UserName,
               request.DisplayName, request.Email, request.FirstName, request.LastName);

            var actionItemOtherActionParty = await unitOfWork.ActionItemOtherActionPartyRepository.GetQuery()
                .AnyAsync(x => x.ActionItemId == request.ActionItemId && x.UserId == user.Id);

            var role = await _roleManager.FindByNameAsync(Constant.UserRole.UAUCOtherActionParty);

            var isInRole = await _userManager.IsInRoleAsync(user.Id, role.Name);

            if (!isInRole)
            {
                await UserHelper.AddUserRole(unitOfWork, user.Id, role.Name);
            }

            if (!actionItemOtherActionParty)
            {
                var username = UserHelper.UserNameWithoutDomain(user.UserName);

                unitOfWork.ActionItemOtherActionPartyRepository.Add(new ActionItemOtherActionParty
                {
                    UserId = user.Id,
                    ActionItemId = request.ActionItemId,
                    UserName = username,
                    DepartmentId = request.DepartmentId
                });

                var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.ReportId);
                await UserHelper.AddEnterpriseUserMapping(unitOfWork, user.Id, uaucReport.MDEnterpriseId);
                await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCOtherActionParty, user.Id, uaucReport.MDEnterpriseId);
                UaucFunctionHelper.UpdateUserDepartment(unitOfWork, user.Id, request.DepartmentId, uaucReport.MDEnterpriseId);
            }

            await unitOfWork.SaveChangesAsync();

            return true;


        }
    }
}
