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
    public class RevertActionItemCancellationHandler : BaseHandler, ICommandHandler<RevertActionItemCancellationCommand, bool>
    {
        private readonly IComponentContext _componentContext;
        private readonly IApplicationSignInManager _signInManager;

        public RevertActionItemCancellationHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext,
            IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }
        public bool Execute(RevertActionItemCancellationCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(RevertActionItemCancellationCommand request)
        {
            var entity = await unitOfWork.ActionItemRepository.GetByIdAsync(request.RecordId);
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
                Duedate = entity.DueDate,
                Title = entity.ActionDescription,
                UserRemark = request.Remark,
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
