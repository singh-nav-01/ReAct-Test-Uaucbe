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
    public class RevertReassignActionPartyHandler : BaseHandler, ICommandHandler<RevertReassignActionPartyCommand, bool>
    {
        private readonly IComponentContext _componentContext;
        private readonly IApplicationSignInManager _signInManager;

        public RevertReassignActionPartyHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext,
            IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }
        public bool Execute(RevertReassignActionPartyCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(RevertReassignActionPartyCommand request)
        {
            var entity = await unitOfWork.ActionItemRepository.GetByIdAsync(request.RecordId);
            entity.ReassignedActionPartyId = null;
            entity.ReassignedActionParty = null;
            entity.ReassignmentApproverId = null;
            entity.ReassignmentApprover = null;
            var uaucReportNo = (await unitOfWork.UAUCReportRepository.GetByIdAsync(entity.UAUCReportId)).ReportNo;

            //core
            entity.UpdatedById = _signInManager.CurrentUserId;

            unitOfWork.ActionItemRepository.Update(entity);

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            await wfBase.Execute(new WorkflowExecutionParam
            {
                RecordId = entity.Id,
                CommandId = request.CommandId,
                UpdatingData = entity,
                UserRemark = request.Remark,
                Duedate = entity.DueDate,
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
    }
}
