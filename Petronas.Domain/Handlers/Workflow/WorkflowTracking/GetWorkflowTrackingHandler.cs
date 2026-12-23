using Petronas.Core.Command;
using Petronas.Core.Extensions;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowTracking;
using Petronas.Domain.Helpers;
using Petronas.Workflow.Model;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowTracking
{
    public class GetWorkflowTrackingHandler : BaseHandler, ICommandHandler<GetWorkflowTrackingsCommand, PaginatedResult<WorkflowTrackingViewModel>>
    {
        public GetWorkflowTrackingHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<PaginatedResult<WorkflowTrackingViewModel>> ExecuteAsync(GetWorkflowTrackingsCommand request)
        {
            var query = unitOfWork.WorkflowHistoryRepository.GetQuery()
                .Where(t => t.RecordId == request.RecordId)
                .Select(t => new WorkflowTrackingViewModel
                {
                    ReferenceNumber = t.ReferenceNumber,
                    UpdatedAt = t.UpdatedAt,
                    ActionBy = t.UpdatedBy.DisplayName,
                    Status = t.ToState,
                    Remark = t.Remark
                });

            var totalCount = query.Count();
            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
            {
                query = query.OrderByDescending(o => o.UpdatedAt);
            }

            var result = await query.Skip(request.PageNumber * request.PageSize)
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
