using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class CheckAllFindingActionItemCloseHandler : BaseHandler, ICommandHandler<CheckAllFindingActionItemCloseCommand, bool>
    {
        private readonly IComponentContext _componentContext;
        public CheckAllFindingActionItemCloseHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext) : base(unitOfWork)
        {
            _componentContext = componentContext;
        }
        public bool Execute(CheckAllFindingActionItemCloseCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(CheckAllFindingActionItemCloseCommand request)
        {

            var findingIds = await unitOfWork.FindingRepository.GetQuery(c => c.UAUCReportId == request.RecordId).Select(c => c.Id).ToListAsync();

            var findingStatus = unitOfWork.WorkflowInstanceRepository.GetQuery(x => findingIds.Contains(x.RecordId))
                                                     .Select(x => x.WorkflowState.DisplayName);

            if (!findingStatus.Contains(Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Closed) && findingIds.Any())
            {

                return false;
            }
            else
            {
                return true;
            }

        }
    }
}
