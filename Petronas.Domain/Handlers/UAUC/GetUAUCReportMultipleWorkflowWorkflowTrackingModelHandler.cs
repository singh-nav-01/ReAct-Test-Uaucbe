using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class GetUaucReportMultipleWorkflowWorkflowTrackingModelHandler : BaseHandler, ICommandHandler<GetUAUCReportMultipleWorkflowWorkflowTrackingModelCommand, List<WorkflowWorkflowTrackingModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        public GetUaucReportMultipleWorkflowWorkflowTrackingModelHandler(IComponentContext container, IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = container;
        }

        public List<WorkflowWorkflowTrackingModel> Execute(GetUAUCReportMultipleWorkflowWorkflowTrackingModelCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<List<WorkflowWorkflowTrackingModel>> ExecuteAsync(GetUAUCReportMultipleWorkflowWorkflowTrackingModelCommand request)
        {
            var result = new List<WorkflowWorkflowTrackingModel>()
            {
                new WorkflowWorkflowTrackingModel
                {
                    ListRecordIds = new List<Guid>{request.Id},
                    RecordType = Constant.RecordType.UAUCReport
                }
            };

            var listFindingIds = await unitOfWork.FindingRepository
                .GetQuery(m => (m.UAUCReportId == request.Id))
                .Select(m => m.Id)
                .ToListAsync();

            result.Add(new WorkflowWorkflowTrackingModel
            {
                ListRecordIds = listFindingIds,
                RecordType = Constant.RecordType.Finding
            });


            var listActionItemIds = await unitOfWork.ActionItemRepository.GetQuery(m => listFindingIds.Contains(m.FindingId))
               .Select(m => m.Id)
               .ToListAsync();

            result.Add(new WorkflowWorkflowTrackingModel
            {
                ListRecordIds = listActionItemIds,
                RecordType = Constant.RecordType.ActionItem
            });

            return result;
        }
    }
}
