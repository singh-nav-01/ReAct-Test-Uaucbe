using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class CreateFindingHandler : BaseHandler, ICommandHandler<FindingCreateCommand, Guid>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        public CreateFindingHandler(IPetronasHistoryTrackingUnitOfWork unitOfWork, IComponentContext componentContext,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }

        public Guid Execute(FindingCreateCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<Guid> ExecuteAsync(FindingCreateCommand request)
        {

            var entity = await unitOfWork.FindingRepository.GetByIdAsync(request.Id);
            var runningNumber = await unitOfWork.FindingRepository.GetQuery()
                .Where(x => x.UAUCReportId == request.UAUCReportId).CountAsync() + 1;
            var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId);
            var uaucReportNo = uaucReport.ReportNo;
            var mdEnterpriseId = uaucReport.MDEnterpriseId;
            var hasActionItem = await unitOfWork.ActionItemRepository.GetQuery()
                    .AnyAsync(c => c.FindingId == request.Id);

            if (hasActionItem && entity == null)
            {
                entity = new Finding
                {
                    Id = request.Id,
                    WorkflowInstanceId = request.WorkflowInstanceId,
                    RunningNumber = runningNumber,
                    FindingCategoryId = request.FindingCategoryId,
                    FindingDetails = request.FindingDetails,
                    UAUCReportId = request.UAUCReportId,
                    MDEnterpriseId = mdEnterpriseId,
                };
                unitOfWork.FindingRepository.Add(entity);
                await unitOfWork.SaveChangesAsync();
            }
            else
            {
                return Guid.Empty;
            }

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            await wfBase.Execute(new WorkflowExecutionParam
            {
                RecordId = entity.Id,
                CommandId = request.CommandId,
                UpdatingData = entity,
                Title = entity.FindingDetails,
                ReferenceNo = AutoGenerateHelper.GetTitleByUaucNumber(Constant.UAUC.ReferenceNoFormat.FindingNo, uaucReportNo, runningNumber),
                OnPostCommandExecution = (recordId, wfCommand, state) =>
                {
                    entity.Status = state.DisplayName;
                    return "";
                }
            });

            await unitOfWork.SaveChangesAsync();
            return request.UAUCReportId;
        }
    }
}
