using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowStateControl;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateControl;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateControl
{
    public class SearchWorkflowStateControlHandler : BaseHandler, ICommandHandler<SearchWorkflowStateControlCommand, PaginatedResult<WorkflowStateControlViewModel>>
    {
        public SearchWorkflowStateControlHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public async Task<PaginatedResult<WorkflowStateControlViewModel>> ExecuteAsync(SearchWorkflowStateControlCommand request)
        {
            var pageIndex = request.PageNumber;
            var result = new List<WorkflowStateControlViewModel>();
            var workflowStateControlQuery = unitOfWork.WorkflowStateControlRepository.GetQuery();

            if (request.WorkflowControlId != null && request.WorkflowControlId != Guid.Empty)
            {
                workflowStateControlQuery = workflowStateControlQuery.Where(d => d.WorkflowControlId == request.WorkflowControlId);
            }

            if (request.WorkflowStateId != null && request.WorkflowStateId != Guid.Empty)
            {
                workflowStateControlQuery = workflowStateControlQuery.Where(d => d.WorkflowStateId == request.WorkflowStateId);
            }
            else
            {
                return new PaginatedResult<WorkflowStateControlViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    0,
                    result);
            }

            var totalCount = await workflowStateControlQuery.CountAsync();

            var lstTypes = EnumHelper.GetListEnumKeyValue(Constant.EnumConstants.WorkflowControlAccessMode).ToList();

            var query = from m in workflowStateControlQuery.AsEnumerable()
                        join t in lstTypes on m.AccessMode equals t.Key
                        select new WorkflowStateControlViewModel
                        {
                            Id = m.Id,
                            WorkflowControlId = m.WorkflowControlId,
                            Name = m.WorkflowControl.Name,
                            Description = m.WorkflowControl.Description,
                            WorkflowStateId = m.WorkflowStateId,
                            AccessMode = m.AccessMode,
                            AccessModeName = t.Value,
                            Order = m.Order,
                            CustomImplementation = m.CustomImplementation
                        };

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.Name);

            result = query
                .Skip(pageIndex * request.PageSize)
                .Take(request.PageSize).ToList();

            return new PaginatedResult<WorkflowStateControlViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
