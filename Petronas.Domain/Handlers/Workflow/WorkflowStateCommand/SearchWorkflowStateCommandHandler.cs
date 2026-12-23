using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowStateCommand;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateCommand;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateCommand
{
    public class SearchWorkflowStateCommandHandler : BaseHandler, ICommandHandler<SearchWorkflowStateCommandCommand, PaginatedResult<WorkflowStateCommandViewModel>>
    {
        public SearchWorkflowStateCommandHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public async Task<PaginatedResult<WorkflowStateCommandViewModel>> ExecuteAsync(SearchWorkflowStateCommandCommand request)
        {
            var pageIndex = request.PageNumber;
            var result = new List<WorkflowStateCommandViewModel>();
            var workflowStateCommands = unitOfWork.WorkflowStateCommandRepository.GetQuery();
            var workflowStates = unitOfWork.WorkflowStateRepository.GetQuery();



            if (request.WorkflowStateId != null && request.WorkflowStateId != Guid.Empty)
            {
                workflowStateCommands = workflowStateCommands.Where(d => d.WorkflowStateId == request.WorkflowStateId);
                var joinStatement = from c in workflowStateCommands
                                    join p in workflowStates on c.NextStateId equals p.Id into ps
                                    from p in ps.DefaultIfEmpty()
                                    select new
                                    {
                                        c.Id,
                                        c.InternalName,
                                        c.DisplayName,
                                        c.Description,
                                        c.WorkflowTaskAction,
                                        c.Order,
                                        NextStateName = p.InternalName
                                    };
                var totalCount = await joinStatement.CountAsync();

                //Order
                if (!string.IsNullOrEmpty(request.OrderBy))
                    joinStatement = joinStatement.OrderByExtensition(request.OrderBy, request.OrderDirection);
                else
                    joinStatement = joinStatement.OrderBy(o => o.Order);

                result = await joinStatement.Skip(pageIndex * request.PageSize)
                    .Take(request.PageSize)
                    .Select(m => new WorkflowStateCommandViewModel
                    {
                        Id = m.Id,
                        InternalName = m.InternalName,
                        DisplayName = m.DisplayName,
                        Description = m.Description,
                        Order = m.Order,
                        WorkflowTaskAction = m.WorkflowTaskAction,
                        NextStateName = m.NextStateName
                    })
                    .ToListAsync();

                return new PaginatedResult<WorkflowStateCommandViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    result);
            }
            else
            {
                return new PaginatedResult<WorkflowStateCommandViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    0,
                    result);
            }
        }
    }
}
