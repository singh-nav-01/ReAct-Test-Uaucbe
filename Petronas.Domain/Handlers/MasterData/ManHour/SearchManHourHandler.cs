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
    public class SearchManHourHandler : BaseHandler, ICommandHandler<SearchManHourCommand, PaginatedResult<ManHourViewModel>>
    {
        public SearchManHourHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<PaginatedResult<ManHourViewModel>> ExecuteAsync(SearchManHourCommand request)
        {
            var query = unitOfWork.UAUCManhourRepository.GetQuery()
                .Select(x => new ManHourViewModel
                {
                    ReportNo = x.ReportNo,
                    Month = x.Month,
                    Year = x.Year,
                    Status = x.Status,
                    Kpi = x.Kpi,
                    KpiValue = x.KpiValue,
                    OpuName = x.Opu.Name,
                    BuName = x.BU.Name,
                    MARSUpdatedAt = x.MARSUpdatedAt,
                });

            if (!string.IsNullOrEmpty(request.ReportNo))
                query = query.Where(x => x.ReportNo.Contains(request.ReportNo));

            if (request.Month != null)
                query = query.Where(x => x.Month == request.Month);

            if (request.Year != null)
                query = query.Where(x => x.Year == request.Year);

            if (!string.IsNullOrEmpty(request.Status))
                query = query.Where(x => x.Status == request.Status);

            if (!string.IsNullOrEmpty(request.Kpi))
                query = query.Where(x => x.Kpi == request.Kpi);

            if (!string.IsNullOrEmpty(request.OpuName))
                query = query.Where(x => x.OpuName.Contains(request.OpuName));

            if (!string.IsNullOrEmpty(request.BuName))
                query = query.Where(x => x.BuName.Contains(request.BuName));

            var totalCount = await query.CountAsync();

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.Year).ThenBy(o => o.Month).ThenBy(o => o.ReportNo);

            var results = await query.Skip(request.PageNumber * request.PageSize)
                                     .Take(request.PageSize)
                                     .ToListAsync();

            return new PaginatedResult<ManHourViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    results);
        }
    }
}
