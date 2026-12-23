using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDLocation
{
    public class SearchIncidentHandler : BaseHandler, ICommandHandler<SearchIncidentCommand, PaginatedResult<IncidentViewModel>>
    {
        public SearchIncidentHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<PaginatedResult<IncidentViewModel>> ExecuteAsync(SearchIncidentCommand request)
        {
            var query = unitOfWork.UAUCIncidentRepository.GetQuery()
                .Select(x => new IncidentViewModel
                {
                    Date = x.IncidentDateTime,
                    IncidentType = x.IncidentType,
                    OpuName = x.Opu.Name,
                    Location = x.LocationName,
                    Status = x.Status,
                    Summary = x.IncidentDescription
                });

            if (request.FromDate != null)
            {
                var fromDate = request.FromDate.Value.Date;
                query = query.Where(d => d.Date >= fromDate);
            }
            if (request.ToDate != null)
            {
                var toDate = request.ToDate.Value.Date.AddDays(1).AddSeconds(-1);
                query = query.Where(d => d.Date <= toDate);
            }

            if (!string.IsNullOrEmpty(request.IncidentType))
                query = query.Where(x => x.IncidentType.Contains(request.IncidentType));

            if (!string.IsNullOrEmpty(request.OpuName))
                query = query.Where(x => x.OpuName.Contains(request.OpuName));

            if (!string.IsNullOrEmpty(request.Location))
                query = query.Where(x => x.Location.Contains(request.Location));

            if (!string.IsNullOrEmpty(request.Summary))
                query = query.Where(x => x.Summary.Contains(request.Summary));

            var totalCount = await query.CountAsync();

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.Date);

            var results = await query.Skip(request.PageNumber * request.PageSize)
                                     .Take(request.PageSize)
                                     .ToListAsync();

            return new PaginatedResult<IncidentViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    results);
        }
    }
}
