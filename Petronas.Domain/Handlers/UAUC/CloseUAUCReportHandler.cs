using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class CloseUaucReportHandler : BaseHandler, ICommandHandler<UAUCReportCloseCommand, bool>
    {
        private readonly IComponentContext _componentContext;
        public CloseUaucReportHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext) : base(unitOfWork)
        {
            _componentContext = componentContext;
        }
        public bool Execute(UAUCReportCloseCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(UAUCReportCloseCommand request)
        {
            var entity = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.RecordId);
            if (entity != null)
            {
                entity.ClosureRemark = request.ClosureRemark;
                unitOfWork.UAUCReportRepository.Update(entity);
                await unitOfWork.SaveChangesAsync();
            }

            var isHasFinding = unitOfWork.FindingRepository.GetQuery().Any(c => c.UAUCReportId == request.RecordId);

            if (!isHasFinding)
            {
                var wfBase = new WorkflowConfigurationBase(_componentContext);
                await wfBase.Execute(new WorkflowExecutionParam
                {
                    RecordId = entity.Id,
                    CommandId = request.CommandId,
                    UpdatingData = entity,
                    Title = entity.Observation,
                    ReferenceNo = entity.ReportNo,
                    UserRemark = request.ClosureRemark,
                    OnPostCommandExecution = (recordId, command, state) =>
                    {
                        entity.Status = state.DisplayName;
                        return "";
                    }
                });

                unitOfWork.UAUCReportRepository.IntegrationJobLog(Constant.TableName.UAUCReport, entity.Id);

                await unitOfWork.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
