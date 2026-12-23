using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Helpers;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem.ActionItem
{
    public class RevertRevisedDueDateHandler : BaseHandler, ICommandHandler<RevertRevisedDueDateCommand, bool>
    {
        private readonly IComponentContext _componentContext;
        private readonly IApplicationSignInManager _signInManager;

        public RevertRevisedDueDateHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext,
            IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }
        public bool Execute(RevertRevisedDueDateCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(RevertRevisedDueDateCommand request)
        {
            var entity = await unitOfWork.ActionItemRepository.GetByIdAsync(request.RecordId);
            var uaucReportNo = (await unitOfWork.UAUCReportRepository.GetByIdAsync(entity.UAUCReportId)).ReportNo;
            entity.RevisedDueDate = null;
            entity.HasApprovedRevisedDueDate = false;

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
    }
}
