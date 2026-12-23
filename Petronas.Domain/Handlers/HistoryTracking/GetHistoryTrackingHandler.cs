using Petronas.Core.Command;
using Petronas.Core.Extensions;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.HistoryTracking;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.HistoryTracking;
using Petronas.Model.Entities;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.HistoryTracking
{
    public class GetHistoryTrackingHandler : BaseHandler, ICommandHandler<GetMultipleHistoryTrackingsCommand, PaginatedResult<HistoryTrackingViewModel>>
    {
        public GetHistoryTrackingHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }
        public async Task<PaginatedResult<HistoryTrackingViewModel>> ExecuteAsync(GetMultipleHistoryTrackingsCommand request)
        {
            if (request == null || request.ListModels == null || !request.ListModels.Any()) return null;

            //common query
            var query = unitOfWork.HistoryTrackingValueRepository.GetQuery()
                .Where(t => t.HistoryTracking != null);

            //union all subquery
            IQueryable<HistoryTrackingValue> queryUnionAll = null;
            foreach (var command in request.ListModels)
            {
                var currentQuery = query
                    .Where(t => command.ListRecordIds.Contains(t.HistoryTracking.RecordId)
                                && command.RecordType == t.HistoryTracking.RecordType);

                queryUnionAll = queryUnionAll == null ? currentQuery : queryUnionAll.Concat(currentQuery);
            }

            //get result
            var queryResult = queryUnionAll
                .Select(t => new HistoryTrackingViewModel
                {
                    Id = t.Id,
                    ObjectName = t.HistoryTracking.ObjectName,
                    SubObjectName = t.HistoryTracking.SubObjectName,
                    PropertyName = t.ColumnName,
                    OldValue = t.OldValue,
                    NewValue = t.NewValue,
                    InsertedAtDate = t.InsertedAt,
                    Action = t.Action,
                    ActionBy = t.InsertedBy.DisplayName,
                    Remarks = string.Empty,
                });

            var totalCount = queryResult.Count();

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
            {
                queryResult = queryResult.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }
            else
            {
                queryResult = queryResult.OrderByDescending(o => o.InsertedAtDate);
            }

            var result = await queryResult
                .Skip(request.PageNumber * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();
            result.ForEach(t => { t.InsertedAtDate = t.InsertedAtDate.ConvertToLocalTime(); });
            return new PaginatedResult<HistoryTrackingViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}