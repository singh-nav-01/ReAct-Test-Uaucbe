using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetTotalUAUCLineChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetTotalUAUCLineChartCommand, TotalUAUCLineChartViewModel>
    {
        public GetTotalUAUCLineChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<TotalUAUCLineChartViewModel> ExecuteAsync(GetTotalUAUCLineChartCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,

                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,

                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsSafeAct = d.IsSafeAct,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    AiscObservationSource = d.AiscObservationSource,
                    IsNearMiss = d.IsNearMiss,
                });

            query = query.Where(x => x.IsNearMiss == false);

            query = this.ApplyFilter(query, request);

            var grpDateItems = query.GroupBy(d => new { d.ObservationDateTime, d.IsUnsafeAct, d.IsUnsafeCondition, d.IsSafeAct, d.Status })
                .Select(grp => new UAUCInsightDateTypeGroupDto()
                {
                    Date = grp.Key.ObservationDateTime,
                    IsUnsafeAct = grp.Key.IsUnsafeAct,
                    IsUnsafeCondition = grp.Key.IsUnsafeCondition,
                    IsSafeAct = grp.Key.IsSafeAct,
                    Status = grp.Key.Status,
                    Count = grp.Count()
                })
                .ToList();

            var result = new TotalUAUCLineChartViewModel()
            {
                Total = grpDateItems.Sum(d => d.Count)
            };
            foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
            {
                result.Labels.Add(dt.ToString(Constant.UAUCInsight.DateMonthFormat));
            }
            #region Old code - Show node by range
            //// Binding Labels
            //this.CaculateTotalByDateRange(request, grpDateItems.AsQueryable(), (date, countItems, isShow) =>
            //{
            //    result.Labels.Add(date.ToString(Constant.UAUCInsight.DateMonthFormat));
            //    return "";
            //}, (d => d.IsUnsafeAct == true)); 
            #endregion

            #region UnsafeAct
            var unsafeActItem = new TotalUAUCLineChartModel
            {
                Name = Constant.UAUC.HazardClassification.UnsafeAct,
                Color = Constant.UAUCInsight.HazardClassificationColor.UnsafeAct,
                Count = grpDateItems.Where(d => d.IsUnsafeAct 
                            && d.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed)
                        .Sum(d => d.Count),
                Tooltip = "For Observation Type \"Unsafe Act\" only \"Report Status = Closed\" were applicable for analytical dashboard reading"
            };

            foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
            {
                var uaucChartItem = new TotalUAUCLineChartItem()
                {
                    Type = Constant.UAUC.HazardClassification.UnsafeAct,
                    Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                    Value = grpDateItems.Where(d => d.IsUnsafeAct 
                                && d.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed 
                                && d.Date.Value.Date == dt)
                            .Sum(d => d.Count),
                };

                unsafeActItem.Data.Add(uaucChartItem);
            }
            #region Old cpde - Show node by range
            //this.CaculateTotalByDateRange(request, grpDateItems.AsQueryable(), (date, countItems, isShow) =>
            //    {
            //        var uaucChartItem = new UAUCChartItem()
            //        {
            //            Value = countItems,
            //            Type = Constant.UAUC.HazardClassification.UnsafeAct,
            //            Date = date.ToString(Constant.UAUCInsight.DateFormat)
            //        };

            //        unsafeActItem.Data.Add(uaucChartItem);
            //        return "";
            //    }, (d => d.IsUnsafeAct == true));
            #endregion

            result.Items.Add(unsafeActItem);
            #endregion

            #region UnsafeCondition
            var unsafeConditionItem = new TotalUAUCLineChartModel
            {
                Name = Constant.UAUC.HazardClassification.UnsafeCondition,
                Color = Constant.UAUCInsight.HazardClassificationColor.UnsafeCondition,
                Count = grpDateItems.Where(d => d.IsUnsafeCondition).Sum(d => d.Count),
                Tooltip = "For Observation Type \"Unsafe Condition\" only \"Report Status = Endorsed / Approved / Closed\" were applicable for analytical dashboard reading"
            };

            foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
            {
                var uaucChartItem = new TotalUAUCLineChartItem()
                {
                    Type = Constant.UAUC.HazardClassification.UnsafeCondition,
                    Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                    Value = grpDateItems.Where(d => d.IsUnsafeCondition && d.Date.Value.Date == dt).Sum(d => d.Count),
                };

                unsafeConditionItem.Data.Add(uaucChartItem);
            }

            result.Items.Add(unsafeConditionItem);
            #endregion

            #region SafeAct
            var safeActItem = new TotalUAUCLineChartModel
            {
                Name = Constant.UAUC.HazardClassification.SafeAct,
                Color = Constant.UAUCInsight.HazardClassificationColor.SafeAct,
                Count = grpDateItems.Where(d => d.IsSafeAct 
                            && d.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed)
                        .Sum(d => d.Count),
                Tooltip = "For Observation Type \"Safe Act\" only \"Report Status = Closed \" were applicable for analytical dashboard reading"
            };

            foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
            {
                var uaucChartItem = new TotalUAUCLineChartItem()
                {
                    Type = Constant.UAUC.HazardClassification.SafeAct,
                    Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                    Value = grpDateItems.Where(d => d.IsSafeAct 
                                && d.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed
                                && d.Date.Value.Date == dt)
                            .Sum(d => d.Count),
                };

                safeActItem.Data.Add(uaucChartItem);
            }

            result.Items.Add(safeActItem);
            #endregion

            return result;
        }
    }
}
