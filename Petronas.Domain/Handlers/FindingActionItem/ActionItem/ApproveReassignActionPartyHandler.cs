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
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class ApproveReassignActionPartyHandler : BaseHandler, ICommandHandler<ApproveReassignActionPartyCommand, bool>
    {
        private readonly IComponentContext _componentContext;
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;
        private readonly IApplicationSignInManager _signInManager;
        public ApproveReassignActionPartyHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext, PetronasUserManager userManager,
            PetronasRoleManager roleManager, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            unitOfWork.DataContext.Container = componentContext;
        }
        public bool Execute(ApproveReassignActionPartyCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(ApproveReassignActionPartyCommand request)
        {

            var entity = await unitOfWork.ActionItemRepository.GetByIdAsync(request.RecordId);
            var oldApId = entity.ActionPartyId;
            var oldAp = entity.ActionParty;
            entity.ActionPartyId = entity.ReassignedActionPartyId;
            entity.ActionParty = entity.ReassignedActionParty;
            entity.ReassignedActionPartyId = null;
            entity.ReassignedActionParty = null;

            entity.ReassignmentApproverId = oldApId;
            entity.ReassignmentApprover = oldAp;

            var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(entity.UAUCReportId);
            var uaucReportNo = uaucReport.ReportNo;
            var mdEnterpriseId = uaucReport.MDEnterpriseId;

            //core
            entity.UpdatedById = _signInManager.CurrentUserId;

            unitOfWork.ActionItemRepository.Update(entity);

            //Add role user ActionParty
            if (entity.ActionPartyId.HasValue)
            {
                var actionPartyId = entity.ActionPartyId.Value;
                var isInRoleActionParty = await _userManager.IsInRoleAsync(actionPartyId, Constant.UserRole.UAUCActionParty);
                if (!isInRoleActionParty)
                {
                    await UserHelper.AddUserRole(unitOfWork, actionPartyId, Constant.UserRole.UAUCActionParty);
                }
                await UserHelper.AddEnterpriseUserMapping(unitOfWork, actionPartyId, mdEnterpriseId);
                await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCActionParty, actionPartyId, mdEnterpriseId);

            }
            var wfBase = new WorkflowConfigurationBase(_componentContext);
            await wfBase.Execute(new WorkflowExecutionParam
            {
                RecordId = entity.Id,
                CommandId = request.CommandId,
                UpdatingData = entity,
                Title = entity.ActionDescription,
                Duedate = entity.DueDate,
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
    }
}
