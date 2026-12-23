using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowConfiguration;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowConfiguration
{
    public class SearchWorkflowConfigurationHandler : BaseHandler, ICommandHandler<SearchWorkflowConfigurationCommand, PaginatedResult<WorkflowConfigurationViewModel>>
    {
        public SearchWorkflowConfigurationHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public async Task<PaginatedResult<WorkflowConfigurationViewModel>> ExecuteAsync(SearchWorkflowConfigurationCommand request)
        {
            var pageIndex = request.PageNumber;

            var q = unitOfWork.WorkflowConfigurationRepository.GetQuery();

            if (!string.IsNullOrEmpty(request.Keyword))
            {
                q = q.Where(d => d.Name == request.Keyword);

            }
            var totalCount = await q.CountAsync();

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                q = q.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                q = q.OrderBy(o => o.Name);

            var result = await q.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .Select(m => new WorkflowConfigurationViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description
                })
                .ToListAsync();

            return new PaginatedResult<WorkflowConfigurationViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
