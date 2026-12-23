using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Helpers;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem.ActionItem
{
    public class CancelActionItemHandler : BaseHandler, ICommandHandler<CancelActionItemCommand, bool>
    {
        private readonly IComponentContext _componentContext;

        public CancelActionItemHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext) :
            base(unitOfWork)
        {
            _componentContext = componentContext;
        }
        public bool Execute(CancelActionItemCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(CancelActionItemCommand request)
        {
            try
            {
                var entity = await unitOfWork.ActionItemRepository.GetByIdAsync(request.RecordId);
                var reportNo = (await unitOfWork.UAUCReportRepository.GetByIdAsync(entity.UAUCReportId)).ReportNo;

                var wfBase = new WorkflowConfigurationBase(_componentContext);
                await wfBase.Execute(new WorkflowExecutionParam
                {
                    RecordId = entity.Id,
                    CommandId = request.CommandId,
                    UpdatingData = entity,
                    UserRemark = request.Remark,
                    Duedate = entity.DueDate,
                    Title = entity.ActionDescription,
                    ReferenceNo = AutoGenerateHelper.GetTitleByUaucNumber(Constant.UAUC.ReferenceNoFormat.ActionItemNo, reportNo, entity.RunningNumber),
                    OnPostCommandExecution = (recordId, command, state) =>
                    {
                        entity.Status = state.DisplayName;
                        return "";
                    }
                });

                await unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
