using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.RCDMonthlyReport;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.RCDMonthlyReport;

namespace Petronas.Domain.Handlers.RCDMonthlyReport
{
    public class SearchRCDMonthlyReportHandler : BaseHandler,
        ICommandHandler
            <SearchRCDMonthlyReportCommand, PaginatedResult<RCDMonthlyReportViewModel>>
    {

        public SearchRCDMonthlyReportHandler(IPetronasUnitOfWork unitOfWork) :
                base(unitOfWork)
        {
        }

        public PaginatedResult<RCDMonthlyReportViewModel> Execute(
            SearchRCDMonthlyReportCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<PaginatedResult<RCDMonthlyReportViewModel>> ExecuteAsync(
            SearchRCDMonthlyReportCommand request)
        {
            var pageIndex = request.PageNumber;
            var q = unitOfWork.RCDMonthlyReportRepository.GetQuery();

            // Search
            if (request.ReportingPeriodMonth.HasValue)
                q = q.Where(c => c.ReportingPeriodMonth == request.ReportingPeriodMonth);

            if (request.ReportingPeriodYear.HasValue)
                q = q.Where(c => c.ReportingPeriodYear == request.ReportingPeriodYear);

            if (request.BuEnterpriseId.HasValue)
            {
                //Get all root location 
                var enterprises = await unitOfWork.MDEnterpriseRepository.GetQuery()
                .Select(t => new TreeNodeViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    ParentId = t.EnterpriseParentId
                }).ToListAsync();

                var enterprise = EnterpriseLocationHelper.GetLowerEnterpriseIds(enterprises, request.BuEnterpriseId.Value).ToList();

                q = q.Where(c => enterprise.Contains(c.MDEnterpriseId));
            }

            var totalCount = await q.CountAsync();

            var query = q.Select(e => new RCDMonthlyReportViewModel
            {
                Id = e.Id,
                ReportNo = e.ReportNo,
                LocationName = e.Location.Name,
                Status = e.Status,
                Remark = e.Remark
            });

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.ReportNo);

            var result = await query.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize).ToListAsync();

            return new PaginatedResult<RCDMonthlyReportViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}