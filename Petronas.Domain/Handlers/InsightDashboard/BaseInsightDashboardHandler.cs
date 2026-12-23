using Petronas.Core.Common;
using Petronas.Core.Model;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using System.Linq;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant.UAUC;

namespace Petronas.Domain.Handlers
{
    public class BaseInsightDashboardHandler : BaseHandler
    {
        public readonly IApplicationSignInManager _signInManager;

        public BaseInsightDashboardHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
            unitOfWork.DataContext.Database.CommandTimeout = 360;
        }

        protected async Task UpdateHierachyToRequestAsync(IEnterpriseCommand request)
        {
            request.IsMisc = _signInManager.IsMisc;
            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                    break;
                case Constant.UAUCInsight.TabName.BU:
                    //request.BusinessUnitId = _signInManager.BuId; // Don't use BuId on new feature
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    request.CurrentLocation = _signInManager.CurrentLocation;

                    var organizationTreeData = HierarchyHelper.TryGetOrganizationTree();
                    if (organizationTreeData == null)
                        return;

                    if (request.SubBuId != null)
                    {
                        var selectedNode = HierarchyHelper.FindCurrentSelectedNode(organizationTreeData, request.SubBuId.Value);
                        if (selectedNode != null)
                        {
                            request.ChildOrgs = selectedNode.Children.Select(x => new OrganizationNodeModel()
                            {
                                Id = x.Id,
                                Name = x.Name,
                                ColorCode = x.ColorCode,
                            })
                                .ToList();
                            foreach (var child in request.ChildOrgs)
                            {
                                var childNode = selectedNode.Children.FirstOrDefault(x => x.Id == child.Id);
                                child.LeafOpuIds = HierarchyHelper.GetOpuLeafIds(childNode, true);
                            }
                        }
                    }
                    else if (request.CurrentLocation != null)
                    {
                        var selectedNode = HierarchyHelper.FindCurrentSelectedNode(organizationTreeData, request.CurrentLocation.Id);
                        if (selectedNode != null)
                        {
                            request.ChildLocations = selectedNode.Children.Select(x => new Core.Model.LocationModel
                            {
                                Id = x.Id,
                                Name = x.Name,
                                ColorCode = x.ColorCode,
                            }).ToList();
                            foreach (var child in request.ChildLocations)
                            {
                                var childNode = selectedNode.Children.FirstOrDefault(x => x.Id == child.Id);
                                child.LeafLocationIds = HierarchyHelper.GetLocationLeafIds(childNode);
                            }
                        }
                    }
                    break;
            }
        }

        protected IQueryable<UAUCInsightDto> ApplyFilter(IQueryable<UAUCInsightDto> query, InsightDashboardBaseCommand request, bool isFilterDate = true)
        {
            query = query.Where(d => d.ObservationDateTime != null);
            query = query.Where(d => d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Endorsed
                                    || d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Approved
                                    || d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Closed);
            query = query.Where(d => d.IsHideForUAUC != true);
            query = query.Where(d => !d.IsWFH);

            if (isFilterDate)
            {
                if (request.StartDate != null)
                {
                    var fromDate = request.StartDate.Value.Date;
                    query = query.Where(d => d.ObservationDateTime >= fromDate);
                }
                if (request.EndDate != null)
                {
                    var toDate = request.EndDate.Value.Date.AddDays(1).AddSeconds(-1);
                    query = query.Where(d => d.ObservationDateTime <= toDate);
                }
            }
            switch (request.ReporterType)
            {
                case Constant.UAUCInsight.ReporterType.Staff:
                    query = query.Where(d => d.IsStaff);
                    break;
                case Constant.UAUCInsight.ReporterType.Contractor:
                    query = query.Where(d => !d.IsStaff);
                    break;
            }

            if (request.BuId != null)
            {
                query = query.Where(d => d.BuId == request.BuId || d.BuPdtId == request.BuId);
            }
            if (request.OpuLeafIds.Any())
            {
                query = query.Where(d => request.OpuLeafIds.Contains(d.OpuId) || request.OpuLeafIds.Contains(d.OpuPdtId.Value));
            }
            if (request.OpuId != null)
            {
                query = query.Where(d => d.OpuId == request.OpuId || d.OpuPdtId == request.OpuId);
            }
            if (request.LocationId != null)
            {
                if (request.LocationLeafIds.Any())
                {
                    var locationLeafIds = request.LocationLeafIds;
                    if (request.LocationId != null)
                        locationLeafIds.Add(request.LocationId.Value);
                    query = query.Where(d => locationLeafIds.Contains(d.LocationId.Value) || locationLeafIds.Contains(d.LocationPdtId.Value));
                }
                else
                    query = query.Where(d => d.LocationId == request.LocationId || d.LocationPdtId == request.LocationId);
            }

            if (!string.IsNullOrEmpty(request.CompanyOid))
            {
                query = query.Where(x => x.CompanyOid == request.CompanyOid);
            }

            if (request.SponsoringDepartmentId != null)
            {
                query = query.Where(x => x.SponsoringDepartmentId == request.SponsoringDepartmentId);
            }

            if (request.SubDepartmentId.HasValue)
            {
                query = query.Where(x => x.SubDepartmentId == request.SubDepartmentId.Value);
            }

            if (!string.IsNullOrEmpty(request.OracleCompanyName))
                query = query.Where(x => x.OracleCompanyName == request.OracleCompanyName);

            if (request.IsAisc)
            {
                query = query.Where(x => x.AiscObservationSource != null);
            }

            if (request.IsCurrentUser)
            {
                query = query.Where(x => x.ReporterId == _signInManager.CurrentUserId);
            }

            return query;
        }

        protected IQueryable<UAUCInsightV2Dto> ApplyFilterV2(IQueryable<UAUCInsightV2Dto> query, InsightDashboardBaseCommand request, bool isFilterDate = true)
        {
            if (isFilterDate)
            {
                if (request.StartDate != null)
                {
                    var fromDate = request.StartDate.Value.Date;
                    query = query.Where(d => d.ObservationDateTime >= fromDate);
                }
                if (request.EndDate != null)
                {
                    var toDate = request.EndDate.Value.Date.AddDays(1).AddSeconds(-1);
                    query = query.Where(d => d.ObservationDateTime <= toDate);
                }
            }
            switch (request.ReporterType)
            {
                case Constant.UAUCInsight.ReporterType.Staff:
                    query = query.Where(d => d.IsStaff);
                    break;
                case Constant.UAUCInsight.ReporterType.Contractor:
                    query = query.Where(d => !d.IsStaff);
                    break;
            }

            if (request.BuId != null)
            {
                query = query.Where(d => d.BuId == request.BuId || d.BuPdtId == request.BuId);
            }
            if (request.OpuLeafIds.Any())
            {
                query = query.Where(d => request.OpuLeafIds.Contains(d.OpuId) || request.OpuLeafIds.Contains(d.OpuPdtId.Value));
            }
            if (request.OpuId != null)
            {
                query = query.Where(d => d.OpuId == request.OpuId || d.OpuPdtId == request.OpuId);
            }
            if (request.LocationId != null)
            {
                if (request.LocationLeafIds.Any())
                {
                    var locationLeafIds = request.LocationLeafIds;
                    if (request.LocationId != null)
                        locationLeafIds.Add(request.LocationId.Value);
                    query = query.Where(d => locationLeafIds.Contains(d.LocationId.Value) || locationLeafIds.Contains(d.LocationPdtId.Value));
                }
                else
                    query = query.Where(d => d.LocationId == request.LocationId || d.LocationPdtId == request.LocationId);
            }

            if (!string.IsNullOrEmpty(request.CompanyOid))
            {
                query = query.Where(x => x.CompanyOid == request.CompanyOid);
            }

            if (request.SponsoringDepartmentId != null)
            {
                query = query.Where(x => x.SponsoringDepartmentId == request.SponsoringDepartmentId);
            }

            if (request.SubDepartmentId.HasValue)
            {
                query = query.Where(x => x.SubDepartmentId == request.SubDepartmentId.Value);
            }

            if (request.IsAisc)
            {
                query = query.Where(x => x.AiscObservationSource != null);
            }

            return query;
        }

        protected IQueryable<UAUCInsightSearchDto> ApplySearchFilter(IQueryable<UAUCInsightSearchDto> query, InsightDashboardSearchCommand request, bool isFilterDate = true)
        {
            query = query.Where(d => d.ObservationDateTime != null);
            query = query.Where(d => d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Endorsed
                                    || d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Approved
                                    || d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Closed);
            query = query.Where(d => d.IsHideForUAUC != true);
            query = query.Where(d => !d.IsWFH);
            if (isFilterDate)
            {
                if (request.StartDate != null)
                {
                    var fromDate = request.StartDate.Value.Date;
                    query = query.Where(d => d.ObservationDateTime >= fromDate);
                }
                if (request.EndDate != null)
                {
                    var toDate = request.EndDate.Value.Date.AddDays(1).AddSeconds(-1);
                    query = query.Where(d => d.ObservationDateTime <= toDate);
                }
            }
            switch (request.ReporterType)
            {
                case Constant.UAUCInsight.ReporterType.Staff:
                    query = query.Where(d => d.IsStaff);
                    break;
                case Constant.UAUCInsight.ReporterType.Contractor:
                    query = query.Where(d => !d.IsStaff);
                    break;
            }

            if (request.BuId != null)
            {
                query = query.Where(d => d.BuId == request.BuId || d.BuPdtId == request.BuId);
            }
            if (request.OpuLeafIds.Any())
            {
                query = query.Where(d => (d.OpuId.HasValue && request.OpuLeafIds.Contains(d.OpuId.Value))
                                    || request.OpuLeafIds.Contains(d.OpuPdtId.Value));
            }
            if (request.OpuId != null)
            {
                query = query.Where(d => d.OpuId == request.OpuId || d.OpuPdtId == request.OpuId);
            }
            if (request.LocationId != null)
            {
                if (request.LocationLeafIds.Any())
                {
                    var locationLeafIds = request.LocationLeafIds;
                    if (request.LocationId != null)
                        locationLeafIds.Add(request.LocationId.Value);
                    query = query.Where(d => locationLeafIds.Contains(d.LocationId.Value) || locationLeafIds.Contains(d.LocationPdtId.Value));
                }
                else
                    query = query.Where(d => d.LocationId == request.LocationId || d.LocationPdtId == request.LocationId);
            }

            if (!string.IsNullOrEmpty(request.CompanyOid))
            {
                query = query.Where(x => x.CompanyOid == request.CompanyOid);
            }

            if (request.SponsoringDepartmentId != null)
            {
                query = query.Where(x => x.SponsoringDepartmentId == request.SponsoringDepartmentId);
            }

            if (request.SubDepartmentId.HasValue)
            {
                query = query.Where(x => x.SubDepartmentId == request.SubDepartmentId.Value);
            }

            if (request.IsAisc)
            {
                query = query.Where(x => x.AiscObservationSource != null);
            }

            return query;
        }

        //protected IQueryable<UAUCInsightSearchDto> ApplySearchTabsetFilter(IQueryable<UAUCInsightSearchDto> query, SearchZetoCommand request, bool isFilterDate = true)
        //{
        //    query = query.Where(d => d.ObservationDateTime != null);
        //    query = query.Where(d => d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Endorsed
        //                            || d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Approved
        //                            || d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Closed);
        //    if (isFilterDate)
        //    {
        //        if (request.StartDate != null)
        //        {
        //            var fromDate = request.StartDate.Value.Date;
        //            query = query.Where(d => d.ObservationDateTime >= fromDate);
        //        }
        //        if (request.EndDate != null)
        //        {
        //            var toDate = request.EndDate.Value.Date.AddDays(1).AddSeconds(-1);
        //            query = query.Where(d => d.ObservationDateTime <= toDate);
        //        }
        //    }
        //    if (request.Tabset.Any(x => x.BuId != null))
        //    {
        //        var buIds = request.Tabset.Select(x => x.BuId).ToList();
        //        query = query.Where(d => buIds.Contains(d.BuId));
        //    }
        //    if (request.Tabset.Any(x => x.OpuId != null))
        //    {
        //        var opuIds = request.Tabset.Select(x => x.OpuId).ToList();
        //        query = query.Where(d => opuIds.Contains(d.OpuId));
        //    }
        //    if (request.Tabset.Any(x => x.LocationId != null))
        //    {
        //        var locationIds = request.Tabset.Select(x => x.LocationId).ToList();
        //        if (request.LocationLeafIds.Any())
        //            query = query.Where(d => locationIds.Contains(d.LocationId) || request.LocationLeafIds.Contains(d.LocationId.Value));
        //        else
        //            query = query.Where(d => locationIds.Contains(d.LocationId));
        //    }

        //    return query;
        //}

        //protected void CaculateTotalByDateRange<T>(InsightDashboardBaseCommand request, IQueryable<T> grpDateItems, Func<DateTime, int, bool, object> fnCallback, Expression<Func<T, bool>> addExpr = null) where T : ICountModel
        //{
        //    List<KeyValuePair<DateTime, DateTime>> ranges = null;
        //    switch (request.Period)
        //    {
        //        case Constant.UAUCInsight.DateRangeType.LAST_7_DAYS:
        //        case Constant.UAUCInsight.DateRangeType.LAST_WEEK:
        //            ranges = DateTimeHelper.SplitDateRange(request.StartDate.Value.Date, request.EndDate.Value.Date);
        //            break;
        //        case Constant.UAUCInsight.DateRangeType.LAST_MONTH:
        //            ranges = DateTimeHelper.SplitDateRange(request.StartDate.Value.Date, request.EndDate.Value.Date, 5);
        //            break;
        //        case Constant.UAUCInsight.DateRangeType.LAST_QUARTER:
        //            ranges = DateTimeHelper.SplitDateRange(request.StartDate.Value.Date, request.EndDate.Value.Date, 15);
        //            break;
        //        case Constant.UAUCInsight.DateRangeType.LAST_6_MONTHS:
        //            ranges = DateTimeHelper.SplitMonthRange(request.StartDate.Value.Date, request.EndDate.Value.Date);
        //            break;
        //        case Constant.UAUCInsight.DateRangeType.LAST_YEAR:
        //            ranges = DateTimeHelper.SplitMonthRange(request.StartDate.Value.Date, request.EndDate.Value.Date, 2);
        //            break;
        //        default:
        //            double daysSpan = (request.EndDate.Value.Date - request.StartDate.Value.Date).TotalDays;
        //            int roundUpDivide10 = (int)Math.Ceiling(daysSpan / 10);
        //            if (roundUpDivide10 <= 6) // by Day
        //            {
        //                int dayChunkSize = roundUpDivide10;
        //                ranges = DateTimeHelper.SplitDateRange(request.StartDate.Value.Date, request.EndDate.Value.Date, dayChunkSize);
        //            }
        //            else if (7 <= roundUpDivide10 && roundUpDivide10 <= 14) // by Week
        //            {
        //                int weekChunkSize = (int)Math.Ceiling((double)roundUpDivide10 / 7);
        //                ranges = DateTimeHelper.SplitDateRange(request.StartDate.Value.Date, request.EndDate.Value.Date, weekChunkSize * 7);
        //            }
        //            else if (15 <= roundUpDivide10 && roundUpDivide10 <= 183) // by Month
        //            {
        //                int monthChunkSize = (int)Math.Ceiling((double)roundUpDivide10 / 30);
        //                ranges = DateTimeHelper.SplitMonthRange(request.StartDate.Value.Date, request.EndDate.Value.Date, monthChunkSize);
        //            }
        //            else
        //            {
        //                int yearChunkSize = (int)Math.Ceiling((double)roundUpDivide10 / 365);
        //                ranges = DateTimeHelper.SplitYearRange(request.StartDate.Value.Date, request.EndDate.Value.Date, yearChunkSize);
        //            }
        //            break;
        //    }

        //    if (ranges != null)
        //    {
        //        for (int i = 0; i < ranges.Count; i++)
        //        {
        //            var range = ranges[i];

        //            Expression<Func<T, bool>> finalExpr = (d => range.Key <= d.Date && d.Date <= range.Key.AddDays(1).AddSeconds(-1));
        //            if (addExpr != null)
        //            {
        //                finalExpr = PredicateBuilder.And(finalExpr, addExpr);
        //            }

        //            int countItems = grpDateItems.Where(finalExpr).Sum(d => d.Count);
        //            fnCallback.Invoke(range.Key, countItems, true);

        //            if (request.ShowFirstDayOfMonth)
        //            {
        //                foreach (var dt in DateTimeHelper.EachDay(range.Key, range.Value))
        //                {
        //                    if (dt != range.Key && dt != range.Value && dt == new DateTime(dt.Year, dt.Month, 1))
        //                        fnCallback.Invoke(dt, 0, false);
        //                }
        //            }

        //            if (i == ranges.Count - 1)
        //            {
        //                Expression<Func<T, bool>> final2Expr = (d => (range.Value <= d.Date && d.Date <= range.Value.AddDays(1).AddSeconds(-1)));
        //                if (addExpr != null)
        //                {
        //                    final2Expr = PredicateBuilder.And(final2Expr, addExpr);
        //                }
        //                int countEndItems = grpDateItems.Where(final2Expr).Sum(d => d.Count);
        //                fnCallback.Invoke(range.Value, countEndItems, true);
        //            }
        //        }
        //    }
        //}
    }
}