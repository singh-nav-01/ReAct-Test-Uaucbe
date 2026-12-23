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
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem.ActionItem
{
    public class RevertVerifyActionItemHandler : BaseHandler, ICommandHandler<RevertVerifyCommand, bool>
    {
        private readonly IComponentContext _componentContext;
        private readonly IApplicationSignInManager _signInManager;

        public RevertVerifyActionItemHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext,
            IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }
        public bool Execute(RevertVerifyCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(RevertVerifyCommand request)
        {
            var actionItem = await unitOfWork.ActionItemRepository.GetByIdAsync(request.RecordId);
            var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(actionItem.UAUCReportId);

            actionItem.IsVerified = false;
            // get type of master data (Completion Status)
            var enumCompletionStatus = unitOfWork.EnumerationItemRepository.GetQuery(x =>
                x.Enumeration.Name.Contains(Constant.Enumeration.UAUCActionCompletionStatus) &&
                x.Name.Contains(Constant.EnumerationItem.Open) && !x.IsDeleted).FirstOrDefault();

            // assign data to update when action item is unverified
            actionItem.RevisedDueDate = null;
            actionItem.CompletionStatusId = enumCompletionStatus?.Id ?? Guid.Empty;
            actionItem.CompletionRemark = null;
            actionItem.CompletionDate = null;

            //core
            actionItem.UpdatedById = _signInManager.CurrentUserId;

            unitOfWork.ActionItemRepository.Update(actionItem);

            var actionVerifiers =
                unitOfWork.ActionVerifierRepository.GetQuery(c => c.ActionItemId == actionItem.Id).ToList();
            foreach (var actionVerifier in actionVerifiers)
            {
                actionVerifier.IsVerified = false;
                unitOfWork.ActionVerifierRepository.Update(actionVerifier);
            }

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            await wfBase.Execute(new WorkflowExecutionParam
            {
                RecordId = actionItem.Id,
                CommandId = request.CommandId,
                UpdatingData = actionItem,
                UserRemark = request.Remark,
                Duedate = actionItem.DueDate,
                Title = actionItem.ActionDescription,
                ReferenceNo = AutoGenerateHelper.GetTitleByUaucNumber(Constant.UAUC.ReferenceNoFormat.ActionItemNo, uaucReport.ReportNo, actionItem.RunningNumber),
                OnPostCommandExecution = (recordId, command, state) =>
                {
                    actionItem.Status = state.DisplayName;
                    return "";
                }
            });

            await unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
