using Petronas.Core.Command;
using Petronas.Core.Extensions;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowTracking;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities.Workflow;
using Petronas.Workflow.Model;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowTracking
{
    public class GetMultipleWorkflowTrackingHandler : BaseHandler, ICommandHandler<GetMultipleWorkflowTrackingsCommand, PaginatedResult<WorkflowTrackingViewModel>>
    {
        public GetMultipleWorkflowTrackingHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public PaginatedResult<WorkflowTrackingViewModel> Execute(GetMultipleWorkflowTrackingsCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<PaginatedResult<WorkflowTrackingViewModel>> ExecuteAsync(GetMultipleWorkflowTrackingsCommand request)
        {
            //common query
            var query = unitOfWork.WorkflowHistoryRepository.GetQuery();

            //union all subquery
            IQueryable<WorkflowHistory> queryUnionAll = null;
            foreach (var command in request.ListModels)
            {
                var currentQuery = query
                    .Where(t => command.ListRecordIds.Contains(t.RecordId));

                queryUnionAll = queryUnionAll == null ? currentQuery : queryUnionAll.Concat(currentQuery);
            }

            var queryResult = queryUnionAll.Select(t => new WorkflowTrackingViewModel
            {
                ReferenceNumber = t.ReferenceNumber,
                UpdatedAt = t.UpdatedAt,
                ActionBy = t.UpdatedBy.DisplayName,
                Status = t.ToState,
                Remark = t.Remark
            });

            var totalCount = queryResult.Count();
            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                queryResult = queryResult.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
            {
                queryResult = queryResult.OrderByDescending(o => o.UpdatedAt);
            }

            var result = await queryResult.Skip(request.PageNumber * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();
            result.ForEach(t => { t.UpdatedAt = t.UpdatedAt.ConvertToLocalTime(); });
            return new PaginatedResult<WorkflowTrackingViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    result);
        }
    }
}
