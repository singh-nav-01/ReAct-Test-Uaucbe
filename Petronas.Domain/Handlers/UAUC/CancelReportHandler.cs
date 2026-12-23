using Autofac;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class CancelReportHandler : BaseHandler, ICommandHandler<UAUCReportCancelCommand, bool>
    {
        private readonly IComponentContext _componentContext;
        public CancelReportHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext) : base(unitOfWork)
        {
            _componentContext = componentContext;
        }
        public bool Execute(UAUCReportCloseCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(UAUCReportCancelCommand request)
        {
            var entity = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.RecordId);

            unitOfWork.FindingRepository.Delete(t => t.UAUCReportId == request.RecordId);
            unitOfWork.ActionItemRepository.Delete(t => t.UAUCReportId == request.RecordId);

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            await wfBase.Execute(new WorkflowExecutionParam
            {
                RecordId = entity.Id,
                CommandId = request.CommandId,
                UpdatingData = entity,
                Title = entity.Observation,
                ReferenceNo = entity.ReportNo,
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
