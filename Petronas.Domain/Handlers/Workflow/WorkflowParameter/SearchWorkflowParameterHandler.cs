using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowParameter;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Workflow.WorkflowParameter;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowParameter
{
    public class SearchWorkflowParameterHandler : BaseHandler, ICommandHandler<SearchWorkflowParameterCommand, PaginatedResult<WorkflowParameterViewModel>>
    {
        public SearchWorkflowParameterHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public async Task<PaginatedResult<WorkflowParameterViewModel>> ExecuteAsync(SearchWorkflowParameterCommand request)
        {
            var pageIndex = request.PageNumber;

            var q = unitOfWork.WorkflowParameterRepository.GetQuery();

            q = q.Where(d => d.WorkflowConfigurationId == request.WorkflowConfigurationId);


            var totalCount = await q.CountAsync();

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                q = q.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                q = q.OrderBy(o => o.Name);

            var result = await q.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .Select(m => new WorkflowParameterViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    CustomImplementation = m.CustomImplementation,
                    WorkflowConfigurationId = m.WorkflowConfigurationId
                })
                .ToListAsync();

            return new PaginatedResult<WorkflowParameterViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
