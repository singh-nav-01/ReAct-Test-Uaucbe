using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Helpers;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class ReassignActionPartyHandler : BaseHandler, ICommandHandler<ReassignActionPartyCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;
        private readonly IComponentContext _componentContext;
        public ReassignActionPartyHandler(IPetronasUnitOfWork unitOfWork, PetronasUserManager userManager,
            PetronasRoleManager roleManager, IComponentContext componentContext, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
        }
        public bool Execute(ReassignActionPartyCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(ReassignActionPartyCommand request)
        {
            var newActionParty = await UserHelper.GetOrCreateUserAd(unitOfWork, _signInManager, request.NewActionPartyId, request.UserName,
              request.DisplayName, request.Email, request.FirstName, request.LastName);

            var entity = await unitOfWork.ActionItemRepository.GetByIdAsync(request.RecordId);
            entity.ReassignedActionPartyId = newActionParty.Id;
            entity.ReassignedActionParty = UserHelper.UserNameWithoutDomain(newActionParty.UserName);
            var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(entity.UAUCReportId);
            var uaucReportNo = uaucReport.ReportNo;
            var mdEnterpriseId = uaucReport.MDEnterpriseId;
            await AssignUserRole(newActionParty.Id, Constant.UserRole.UAUCActionParty, mdEnterpriseId);

            var reassignmentApproverId = await unitOfWork.UserRepository.GetQueryById(newActionParty.Id).Select(t => t.SuperiorLevel1).FirstOrDefaultAsync();

            if (!reassignmentApproverId.HasValue || !(await unitOfWork.UserRepository.GetQueryById(reassignmentApproverId.Value).AnyAsync()))
            {
                reassignmentApproverId = entity.ActionVerifierId;
            }
            if (reassignmentApproverId.HasValue)
            {
                await AssignUserRole(reassignmentApproverId.Value, Constant.UserRole.UAUCReassignmentApprover, mdEnterpriseId);
                entity.ReassignmentApprover = UserHelper.UserNameWithoutDomain((await unitOfWork.UserRepository.GetQueryById(reassignmentApproverId.Value).Select(t => t.UserName).FirstOrDefaultAsync()));
                entity.ReassignmentApproverId = reassignmentApproverId.Value;
            }

            //core
            entity.UpdatedById = _signInManager.CurrentUserId;

            unitOfWork.ActionItemRepository.Update(entity);

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            await wfBase.Execute(new WorkflowExecutionParam
            {
                RecordId = entity.Id,
                CommandId = request.CommandId,
                UpdatingData = entity,
                Duedate = entity.DueDate,
                UserRemark = request.Remark,
                Title = entity.ActionDescription,
                ReferenceNo = AutoGenerateHelper.GetTitleByUaucNumber(Constant.UAUC.ReferenceNoFormat.ActionItemNo, uaucReportNo, entity.RunningNumber),
                OnPostCommandExecution = (recordId, command, state) =>
                {
                    entity.Status = state.DisplayName;
                    return "";
                }
            });

            await unitOfWork.SaveChangesAsync();
            return true;
        }

        private async Task AssignUserRole(Guid userId, string roleName, Guid mdEnterpriseId)
        {
            await UserHelper.AddUserRole(unitOfWork, userId, roleName);
            await UserHelper.AddEnterpriseUserMapping(unitOfWork, userId, mdEnterpriseId);
            await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCActionParty, userId, mdEnterpriseId);
        }
    }
}
