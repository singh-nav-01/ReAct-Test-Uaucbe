using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowStateEmail;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateEmail;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateEmail
{
    public class SearchWorkflowStateEmailHandler : BaseHandler, ICommandHandler<SearchWorkflowStateEmailCommand, PaginatedResult<WorkflowStateEmailViewModel>>
    {
        public SearchWorkflowStateEmailHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public async Task<PaginatedResult<WorkflowStateEmailViewModel>> ExecuteAsync(SearchWorkflowStateEmailCommand request)
        {
            var pageIndex = request.PageNumber;
            var result = new List<WorkflowStateEmailViewModel>();
            var q = unitOfWork.WorkflowStateEmailRepository.GetQuery();

            if (request.WorkflowStateId != null && request.WorkflowStateId != Guid.Empty)
            {
                q = q.Where(d => d.WorkflowStateId == request.WorkflowStateId);
            }
            else
            {
                return new PaginatedResult<WorkflowStateEmailViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    0,
                    result);
            }

            var totalCount = await q.CountAsync();

            var query = q.Select(m => new WorkflowStateEmailViewModel
            {
                Id = m.Id,
                WorkflowStateId = m.WorkflowStateId,
                Name = m.Name,
                Description = m.Description,
                Subject = m.Subject,
                Body = m.Body,
                CustomImplementation = m.CustomImplementation,
                EmailTemplateId = m.EmailTemplateId,
                EmailTemplateName = m.EmailTemplate != null ? m.EmailTemplate.Name : string.Empty,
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

            return new PaginatedResult<WorkflowStateEmailViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
