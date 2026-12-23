using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.PerformanceReport;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.PerfomanceReport;
using Petronas.Model.Entities.Workflow;

namespace Petronas.Domain.Handlers.PerformanceReport
{
    public class SearchPerformanceReportHandler : BaseHandler, ICommandHandler<SearchPerformanceReportCommand, PaginatedResult<PerfomanceReportViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        public SearchPerformanceReportHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }
        public PaginatedResult<PerfomanceReportViewModel> Execute(SearchPerformanceReportCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<PaginatedResult<PerfomanceReportViewModel>> ExecuteAsync(SearchPerformanceReportCommand request)
        {
            var pageIndex = request.PageNumber;
            var opuIds = _signInManager.ListSelectedOpuIds;

            var workflowInstanceQuery = unitOfWork.WorkflowInstanceRepository.GetQuery();
            var workflowStateQuery = unitOfWork.WorkflowStateRepository.GetQuery();

            //Get Data
            var facilityMonthlyReportQuery = GetFacilityMonthlyReportQuery(opuIds, workflowInstanceQuery, workflowStateQuery);
            var rcdMonthlyReportQuery = GetRcdMonthlyReportQuery(opuIds, workflowInstanceQuery, workflowStateQuery);
            var buMonthlyReportQuery = GetBuMonthlyReportQuery(opuIds);

            var q = buMonthlyReportQuery.Union(rcdMonthlyReportQuery).Union(facilityMonthlyReportQuery);

            //Search
            if (request.Locations != null && request.Locations.Any())
                q = q.Where(c => request.Locations.Contains(c.LocationId));

            //ReportingPeriodYear
            if (request.Year.HasValue)
                q = q.Where(c => c.ReportingPeriodYear == request.Year.Value);

            //ReportingPeriodMonth
            if (request.Month.HasValue)
                q = q.Where(c => c.ReportingPeriodMonth == request.Month.Value);

            //Status
            if (!string.IsNullOrEmpty(request.Status))
                q = q.Where(c => c.Status.Contains(request.Status));

            //HseStatus
            if (!string.IsNullOrEmpty(request.HseStatus))
                q = q.Where(c => c.HseStatus.Contains(request.HseStatus));

            //PsmStatus
            if (!string.IsNullOrEmpty(request.PsmStatus))
                q = q.Where(c => c.PsmStatus.Contains(request.PsmStatus));

            var totalCount = await q.CountAsync();

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                q = q.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                q = q.OrderBy(o => o.TypeOfReport);

            var result = await q.Skip(pageIndex * request.PageSize).Take(request.PageSize).ToListAsync();

            return new PaginatedResult<PerfomanceReportViewModel>(
              request.PageNumber,
              request.PageSize,
              totalCount,
              result);
        }

        private IQueryable<PerfomanceReportViewModel> GetFacilityMonthlyReportQuery(List<Guid> opuIds, IQueryable<WorkflowInstance> workflowInstanceQuery,
            IQueryable<WorkflowState> workflowStateQuery)
        {
            var facilityMonthlyReportQuery = unitOfWork.FacilityMonthlyReportRepository.GetQuery()
                                                       .Where(x => opuIds.Contains(x.MDEnterpriseId));

            var query = from fac in facilityMonthlyReportQuery
                        join wfi in workflowInstanceQuery
                            on fac.Id equals wfi.RecordId
                        select new
                        {
                            FacilityMonthlyReport = fac,
                            WorkflowStateId = wfi.WorkflowStateId
                        };

            var hseQuery = from item in query
                               //HseStatus
                           from wfsHse in workflowStateQuery.Where(x => x.Id == item.WorkflowStateId && x.WorkflowConfiguration.Name == WorkflowConfigurationConstant.WorkflowName.HSEFacilityReport)
                           select new
                           {
                               FacilityMonthlyReport = item.FacilityMonthlyReport,
                               HseStatus = wfsHse != null ? wfsHse.InternalName : string.Empty,
                           };

            var psmQuery = from item in query
                               //PsmStatus
                           from wfsPsm in workflowStateQuery.Where(x => x.Id == item.WorkflowStateId && x.WorkflowConfiguration.Name == WorkflowConfigurationConstant.WorkflowName.PSMFacilityReport)
                           select new
                           {
                               FacilityMonthlyReport = item.FacilityMonthlyReport,
                               PsmStatus = wfsPsm != null ? wfsPsm.InternalName : string.Empty,
                           };

            var q = from hse in hseQuery
                    join psm in psmQuery
                        on hse.FacilityMonthlyReport.Id equals psm.FacilityMonthlyReport.Id
                    select new PerfomanceReportViewModel
                    {
                        Id = hse.FacilityMonthlyReport.Id,
                        ReportNo = hse.FacilityMonthlyReport.ReportNo,
                        TypeOfReport = Constant.ReportType.Individual,
                        DetailUrl = "/web/performance/facility-report/" + hse.FacilityMonthlyReport.Id,
                        ReportingPeriodMonth = hse.FacilityMonthlyReport.ReportingPeriodMonth,
                        ReportingPeriodYear = hse.FacilityMonthlyReport.ReportingPeriodYear,
                        Status = hse.FacilityMonthlyReport.Status,
                        HseStatus = hse != null ? hse.HseStatus : string.Empty,
                        PsmStatus = psm != null ? psm.PsmStatus : string.Empty,
                        Location = hse.FacilityMonthlyReport.Location.Name,
                        LocationId = hse.FacilityMonthlyReport.LocationId,
                        InsertedAt = hse.FacilityMonthlyReport.InsertedAt,
                    };
            return q;
        }

        private IQueryable<PerfomanceReportViewModel> GetRcdMonthlyReportQuery(List<Guid> opuIds, IQueryable<WorkflowInstance> workflowInstanceQuery, IQueryable<WorkflowState> workflowStateQuery)
        {
            var rcdMonthlyReportQuery = unitOfWork.RCDMonthlyReportRepository.GetQuery().Where(x => opuIds.Contains(x.MDEnterpriseId));

            var query = from fac in rcdMonthlyReportQuery
                        join wfi in workflowInstanceQuery
                            on fac.Id equals wfi.RecordId
                        select new
                        {
                            RcdMonthlyReport = fac,
                            WorkflowStateId = wfi.WorkflowStateId
                        };

            var hseQuery = from item in query
                               //HseStatus
                           from wfsHse in workflowStateQuery.Where(
                                   x => x.Id == item.WorkflowStateId
                                   && (x.WorkflowConfiguration.Name == WorkflowConfigurationConstant.WorkflowName.HSETabRCDReport
                                        || x.WorkflowConfiguration.Name == WorkflowConfigurationConstant.WorkflowName.HSETabOPUReportWithoutFacility))
                           select new
                           {
                               RcdMonthlyReport = item.RcdMonthlyReport,
                               HseStatus = wfsHse != null ? wfsHse.InternalName : string.Empty,
                               WorkflowName = wfsHse.WorkflowConfiguration.Name
                           };

            var psmQuery = from item in query
                               //PsmStatus
                           from wfsPsm in workflowStateQuery.Where(x => x.Id == item.WorkflowStateId
                                   && (x.WorkflowConfiguration.Name == WorkflowConfigurationConstant.WorkflowName.PSMTabRCDReport ||
                                       x.WorkflowConfiguration.Name == WorkflowConfigurationConstant.WorkflowName.PSMTabOPUReportWithoutFacility))
                           select new
                           {
                               RcdMonthlyReport = item.RcdMonthlyReport,
                               PsmStatus = wfsPsm != null ? wfsPsm.InternalName : string.Empty,
                               WorkflowName = wfsPsm.WorkflowConfiguration.Name
                           };

            var q = from hse in hseQuery
                    join psm in psmQuery
                        on hse.RcdMonthlyReport.Id equals psm.RcdMonthlyReport.Id
                    select new PerfomanceReportViewModel
                    {
                        Id = hse.RcdMonthlyReport.Id,
                        ReportNo = hse.RcdMonthlyReport.ReportNo,
                        TypeOfReport = hse.WorkflowName == WorkflowConfigurationConstant.WorkflowName.HSETabOPUReportWithoutFacility ? Constant.ReportType.Individual : Constant.ReportType.Consolidate,
                        DetailUrl = "/web/performance/rcd-report/" + hse.RcdMonthlyReport.Id,
                        ReportingPeriodMonth = hse.RcdMonthlyReport.ReportingPeriodMonth,
                        ReportingPeriodYear = hse.RcdMonthlyReport.ReportingPeriodYear,
                        Status = hse.RcdMonthlyReport.Status,
                        HseStatus = hse != null ? hse.HseStatus : string.Empty,
                        PsmStatus = psm != null ? psm.PsmStatus : string.Empty,
                        Location = hse.RcdMonthlyReport.Location.Name,
                        LocationId = hse.RcdMonthlyReport.LocationId,
                        InsertedAt = hse.RcdMonthlyReport.InsertedAt,
                    };
            return q;
        }

        private IQueryable<PerfomanceReportViewModel> GetBuMonthlyReportQuery(List<Guid> opuIds)
        {
            var rcdMonthlyReportQuery = unitOfWork.CentralMonthlyReportRepository.GetQuery()
                                                  .Where(x => opuIds.Contains(x.MDEnterpriseId));

            var q = rcdMonthlyReportQuery.Select(x => new PerfomanceReportViewModel
            {
                Id = x.Id,
                ReportNo = x.ReportNo,
                TypeOfReport = Constant.ReportType.Consolidate,
                DetailUrl = "/web/performance/bu-report/" + x.Id.ToString(),
                ReportingPeriodMonth = x.ReportingPeriodMonth,
                ReportingPeriodYear = x.ReportingPeriodYear,
                Status = x.Status,
                HseStatus = string.Empty,
                PsmStatus = string.Empty,
                Location = x.MdLocation.Name,
                LocationId = x.MdLocationId,
                InsertedAt = x.InsertedAt,
            });

            return q;
        }
    }
}