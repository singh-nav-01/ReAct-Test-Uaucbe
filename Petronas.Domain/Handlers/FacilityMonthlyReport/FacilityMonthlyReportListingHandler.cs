using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FacilityMonthlyReport;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;

namespace Petronas.Domain.Handlers.FacilityMonthlyReport
{
    public class FacilityMonthlyReportListingHandler : BaseHandler, ICommandHandler<FacilityMonthlyReportListingCommand, PaginatedResult<FacilityMonthlyReportListingItemViewModel>>
    {
        private IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        
        public FacilityMonthlyReportListingHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager,
            IComponentContext componentContext) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            _componentContext = componentContext;
        }

        public PaginatedResult<FacilityMonthlyReportListingItemViewModel> Execute(FacilityMonthlyReportListingCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<PaginatedResult<FacilityMonthlyReportListingItemViewModel>> ExecuteAsync(FacilityMonthlyReportListingCommand request)
        {
            var result = new List<FacilityMonthlyReportListingItemViewModel>();
            var facilityReportQuery = unitOfWork.FacilityMonthlyReportRepository.GetQuery().Where(t => t.MDEnterpriseId == request.EnterpriseId && t.ReportingPeriodYear == request.Year);

            if (request.IsQuarterlyReport)
            {
                var monthRange = GetRange(request.Quarter);
                var startMonth = monthRange[0];
                var endMonth = monthRange[1];
                facilityReportQuery = facilityReportQuery.Where(d =>
                    d.ReportingPeriodMonth >= startMonth && d.ReportingPeriodMonth <= endMonth);

            }
            else
            {
                facilityReportQuery = facilityReportQuery.Where(d => d.ReportingPeriodMonth == request.Month);
            }

            var temporaryResultQuery = facilityReportQuery.Select(t => new FacilityMonthlyReportListingItemViewModel
            {
                Id = t.Id,
                ReportNo = t.ReportNo,
                Status = t.Status,
                LocationName = t.Location.Name,
                Type = t.IsOnshore ? Constant.Performance.LocationTypeOfShore.OnShore : Constant.Performance.LocationTypeOfShore.OffShore,
            });

            var totalCount = 0;
            if (request.ForRevertFacilities)
            {
                result = await GetFacilitiesForRevert(result, temporaryResultQuery);
            }
            else
            {
                totalCount = temporaryResultQuery.Count();

                //Order
                if (!string.IsNullOrEmpty(request.OrderBy))
                    temporaryResultQuery = temporaryResultQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);
                else
                    temporaryResultQuery = temporaryResultQuery.OrderByDescending(o => o.ReportNo);

                result = await temporaryResultQuery.Skip(request.PageNumber * request.PageSize).Take(request.PageSize).ToListAsync();
            }

            return new PaginatedResult<FacilityMonthlyReportListingItemViewModel>(
              request.PageNumber,
              request.PageSize,
              totalCount,
              result);
        }

        private async Task<List<FacilityMonthlyReportListingItemViewModel>> GetFacilitiesForRevert(List<FacilityMonthlyReportListingItemViewModel> result, IQueryable<FacilityMonthlyReportListingItemViewModel> temporaryResultQuery)
        {
            // For case revert Facility Report , no need to sort/ order
            result = await temporaryResultQuery.ToListAsync();
            var facilityIds = result.Select(t => t.Id).ToList();
            var subTabStatuses = await unitOfWork.WorkflowInstanceRepository.GetQuery()
                .Where(t => facilityIds.Contains(t.RecordId))
                .GroupBy(t => t.RecordId)
                .Select(t => new
                {
                    t.Key,
                    HSEStatus = t.Where(i => i.WorkflowState.WorkflowConfiguration.Name == WorkflowConfigurationConstant.WorkflowName.HSEFacilityReport).Select(i => i.WorkflowState.DisplayName),
                    PSMStatus = t.Where(i => i.WorkflowState.WorkflowConfiguration.Name == WorkflowConfigurationConstant.WorkflowName.PSMFacilityReport).Select(i => i.WorkflowState.DisplayName),
                }).ToDictionaryAsync(t => t.Key);

            foreach (var facility in result)
            {
                if (subTabStatuses.ContainsKey(facility.Id))
                {
                    facility.HSEStatus = subTabStatuses[facility.Id].HSEStatus.FirstOrDefault();
                    facility.PSMStatus = subTabStatuses[facility.Id].PSMStatus.FirstOrDefault();
                }
            }

            return result;
        }

        public int[] GetRange(int quarter)
        {
            switch (quarter)
            {
                case 1:
                    return new[] { 1, 3 };
                case 2:
                    return new[] { 4, 6 };
                case 3:
                    return new[] { 7, 9 };
                case 4:
                    return new[] { 10, 12 };
            }
            return new int[] { };
        }
    }
}
