using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowState;
using Petronas.Domain.ViewModel.Workflow.WorkflowState;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowState
{
    public class SearchAllWorkflowStateHandler : BaseHandler, ICommandHandler<SearchAllWorkflowStateCommand, PaginatedResult<WorkflowStateViewModel>>
    {
        public SearchAllWorkflowStateHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public async Task<PaginatedResult<WorkflowStateViewModel>> ExecuteAsync(SearchAllWorkflowStateCommand request)
        {
            var q = unitOfWork.WorkflowStateRepository.GetQuery()
                .Where(d => d.WorkflowConfigurationId == request.WorkflowConfigurationId).OrderBy(x => x.Order);

            var totalCount = await q.CountAsync();

            var result = await q.Select(m => new WorkflowStateViewModel
            {
                Id = m.Id,
                InternalName = m.InternalName
            })
                .ToListAsync();

            result.Insert(0, new WorkflowStateViewModel
            {
                Id = Guid.Empty,
                InternalName = Constant.PleaseSelect
            });

            return new PaginatedResult<WorkflowStateViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}



