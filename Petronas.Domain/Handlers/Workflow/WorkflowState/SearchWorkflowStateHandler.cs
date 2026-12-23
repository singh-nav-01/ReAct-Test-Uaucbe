using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowState;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Workflow.WorkflowState;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowState
{
    public class SearchWorkflowStateHandler : BaseHandler, ICommandHandler<SearchWorkflowStateCommand, PaginatedResult<WorkflowStateViewModel>>
    {
        public SearchWorkflowStateHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public async Task<PaginatedResult<WorkflowStateViewModel>> ExecuteAsync(SearchWorkflowStateCommand request)
        {
            var pageIndex = request.PageNumber;

            var q = unitOfWork.WorkflowStateRepository.GetQuery();

            q = q.Where(d => d.WorkflowConfigurationId == request.WorkflowConfigurationId);


            var totalCount = await q.CountAsync();

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                q = q.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                q = q.OrderBy(o => o.Order);

            var result = await q.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .Select(m => new WorkflowStateViewModel
                {
                    Id = m.Id,
                    InternalName = m.InternalName,
                    DisplayName = m.DisplayName,
                    Order = m.Order,
                    IsBegin = m.IsBegin,
                    CustomImplementation = m.CustomImplementation,
                    WorkflowConfigurationId = m.WorkflowConfigurationId
                })
                .ToListAsync();

            return new PaginatedResult<WorkflowStateViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
