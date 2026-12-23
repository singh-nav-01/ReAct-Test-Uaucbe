using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Autofac;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.CentralMonthlyReport;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.CentralMonthlyReport;

namespace Petronas.Domain.Handlers.CentralMonthlyReport
{
    public class CentralMonthlyReportListingHandler : BaseHandler, ICommandHandler<ListingCentralMonthlyReportCommand, PaginatedResult<CentralMonthlyReportListingItemViewModel>>
    {
        private IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        
        public CentralMonthlyReportListingHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }

        public PaginatedResult<CentralMonthlyReportListingItemViewModel> Execute(ListingCentralMonthlyReportCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<PaginatedResult<CentralMonthlyReportListingItemViewModel>> ExecuteAsync(ListingCentralMonthlyReportCommand request)
        {
            var pageIndex = request.PageNumber;
            var q = unitOfWork.CentralMonthlyReportRepository.GetQuery();

            //Search
            if (!string.IsNullOrWhiteSpace(request.Keyword))
                q = q.Where(c => c.MdLocation.Name.Contains(request.Keyword));

            if (request.MdLocationId.HasValue)
                q = q.Where(c => c.MdLocation.Id == request.MdLocationId);

            var totalCount = await q.CountAsync();

            var query = q.Select(e => new CentralMonthlyReportListingItemViewModel
            {
                Id = e.Id,
                ReportNo = e.ReportNo,
                LocationId = e.MdLocationId,
                LocationName = e.MdLocation.Name,
                Status = e.Status,
                ReportingPeriodMonth = e.ReportingPeriodMonth,
                ReportingPeriodYear = e.ReportingPeriodYear,
                InsertedBy = e.InsertedBy.DisplayName,
                InsertedAt = e.InsertedAt,
                UpdatedBy = e.UpdatedBy.DisplayName,
                UpdatedAt = e.UpdatedAt,
            });

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.LocationName);

            var result = await query.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize).ToListAsync();

            return new PaginatedResult<CentralMonthlyReportListingItemViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
