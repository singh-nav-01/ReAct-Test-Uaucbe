using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowStateTask;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateTask;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateTask
{
    public class SearchWorkflowStateTaskHandler : BaseHandler, ICommandHandler<SearchWorkflowStateTaskCommand, PaginatedResult<WorkflowStateTaskViewModel>>
    {
        public SearchWorkflowStateTaskHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public async Task<PaginatedResult<WorkflowStateTaskViewModel>> ExecuteAsync(SearchWorkflowStateTaskCommand request)
        {
            var pageIndex = request.PageNumber;
            var result = new List<WorkflowStateTaskViewModel>();
            var q = unitOfWork.WorkflowStateTaskRepository.GetQuery();

            if (request.WorkflowStateId != null && request.WorkflowStateId != Guid.Empty)
            {
                q = q.Where(d => d.WorkflowStateId == request.WorkflowStateId);
            }
            else
            {
                return new PaginatedResult<WorkflowStateTaskViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    0,
                    result);
            }

            var totalCount = await q.CountAsync();

            var query = q.Select(m => new WorkflowStateTaskViewModel
            {
                Id = m.Id,
                WorkflowStateId = m.WorkflowStateId,
                Name = m.Name,
                Description = m.Description,
                UrlForDetail = m.UrlForDetail,
                RequiredAction = m.RequiredAction,
                CustomImplementation = m.CustomImplementation
            });

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.Name);

            result = await query
                .Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new PaginatedResult<WorkflowStateTaskViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
