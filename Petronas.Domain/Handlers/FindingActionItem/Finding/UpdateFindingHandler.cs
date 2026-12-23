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
    public class UpdateFindingHandler : BaseHandler, ICommandHandler<FindingUpdateCommand, Guid>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        public UpdateFindingHandler(IPetronasHistoryTrackingUnitOfWork unitOfWork, IComponentContext componentContext,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }

        public Guid Execute(FindingUpdateCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<Guid> ExecuteAsync(FindingUpdateCommand request)
        {
            var entity = await unitOfWork.FindingRepository.GetByIdAsync(request.Id);
            var runningNumber = await unitOfWork.FindingRepository.GetQuery()
                .Where(x => x.UAUCReportId == request.UAUCReportId).CountAsync() + 1;
            var uaucReportNo = (await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId)).ReportNo;

            if (entity != null)
            {
                #region update
                entity.FindingCategoryId = request.FindingCategoryId;
                entity.FindingDetails = request.FindingDetails;
                unitOfWork.FindingRepository.Update(entity);
                await unitOfWork.SaveChangesAsync();
                #endregion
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
