using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetPendingForEndorsementByPILineChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetPendingForEndorsementByPILineChartCommand, PendingForEndorsementByPILineChartViewModel>
    {
        public GetPendingForEndorsementByPILineChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<PendingForEndorsementByPILineChartViewModel> ExecuteAsync(GetPendingForEndorsementByPILineChartCommand request)
        {
            await UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Status = d.Status,
                    SubmittedDate = d.SubmittedDate,
                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,
                    SwaCategoryId = d.MDSWACategoryId,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    IsNearMiss = d.IsNearMiss,
                });

            query = query.Where(d => d.IsNearMiss == false);

            #region Filter
            // filter by status Pending Endorsement
            query = query.Where(d => d.IsHideForUAUC != true);
            query = query.Where(d => !d.IsWFH);
            query = query.Where(x => x.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement
            || x.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval);
            switch (request.Category)
            {
                case Constant.UAUCInsight.PendingForEndorsementCategory.SWA:
                    query = query.Where(x => x.SwaCategoryId != null);
                    break;
                case Constant.UAUCInsight.PendingForEndorsementCategory.NON_SWA:
                    query = query.Where(x => x.SwaCategoryId == null);
                    break;
                default:
                    throw new ArgumentException(Constant.ErrorFromServer + "Category should be 'SWA' or 'Non-SWA'");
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

            var endOfToday = DateTime.Today.AddDays(1).AddSeconds(-1);
            DateTime startDate = DateTimeHelper.GetFirstDayOfPreviousQuarter(endOfToday);

            // Get result from first day of previous quarter to current day
            var queryResult = query.Where(x => startDate <= x.SubmittedDate && x.SubmittedDate <= endOfToday)
              .GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc, d.SubmittedDate })
              .Select(grp => new UAUCInsightIncidentDateGroupDto()
              {
                  Date = grp.Key.SubmittedDate,
                  IllnessInjury = grp.Key.IllnessInjury,
                  FireExplosion = grp.Key.FireExplosion,
                  Lopc = grp.Key.Lopc,
                  Count = grp.Count()
              }).ToList();

            // Caculate DateRange
            var dtOffset1 = startDate.AddMonths(1);
            var dtOffset2 = startDate.AddMonths(2);
            var dtOffset3 = startDate.AddMonths(3);
            var dtOffset4 = startDate.AddMonths(4);

            // 0-30 Days
            var grpOneMonthItems = queryResult.Where(x => startDate <= x.Date && x.Date < dtOffset1).ToList();

            // 31-60 Days
            var grpTwoMonthItems = queryResult.Where(x => dtOffset1 <= x.Date && x.Date < dtOffset2).ToList();

            // 61-90 Days
            var grpThreeMonthItems = queryResult.Where(x => dtOffset2 <= x.Date && x.Date < dtOffset3).ToList();

            // 91-120 Days
            var grpFourMonthItems = queryResult.Where(x => dtOffset3 <= x.Date && x.Date < dtOffset4).ToList();

            // > 120 Days
            var grpMoreThanFourMonthItems = queryResult.Where(x => dtOffset4 <= x.Date && x.Date <= endOfToday).ToList();

            #region old code
            //var queryResult = query.Where(x => x.SubmittedDate.HasValue && x.SubmittedDate <= currentDay)
            //  .GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc, d.SubmittedDate })
            //  .Select(grp => new UAUCInsightIncidentDateGroupDto()
            //  {
            //      Date = grp.Key.SubmittedDate,
            //      IllnessInjury = grp.Key.IllnessInjury,
            //      FireExplosion = grp.Key.FireExplosion,
            //      Lopc = grp.Key.Lopc,
            //      Count = grp.Count()
            //  }).ToList();

            //// 0-30 Days
            //var grpOneMonthItems = queryResult.Where(x => x.Date <= currentDay
            // && x.Date >= currentDay.AddDays(-30)).ToList();

            //// 31-60 Days
            //var grpTwoMonthItems = queryResult.Where(x => x.Date < currentDay.AddDays(-30)
            // && x.Date >= currentDay.AddDays(-60)).ToList();

            //// 61-90 Days
            //var grpThreeMonthItems = queryResult.Where(x => x.Date < currentDay.AddDays(-60)
            // && x.Date >= currentDay.AddDays(-90)).ToList();

            //// 91-120 Days
            //var grpFourMonthItems = queryResult.Where(x => x.Date < currentDay.AddDays(-90)
            // && x.Date >= currentDay.AddDays(-120)).ToList();

            //// > 120 Days
            //var grpMoreThanFourMonthItems = queryResult.Where(x => x.Date < currentDay.AddDays(-120)).ToList();
            #endregion

            #endregion

            var result = new PendingForEndorsementByPILineChartViewModel()
            {
                Items = new List<PendingForEndorsementByPILineChartModel>()
                {
                    new PendingForEndorsementByPILineChartModel
                    {
                        Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.IllnessInjury,
                        Data = new List<int>
                        {
                            grpOneMonthItems.Where(x => x.IllnessInjury == true).Sum(x => x.Count),
                            grpTwoMonthItems.Where(x => x.IllnessInjury == true).Sum(x => x.Count),
                            grpThreeMonthItems.Where(x => x.IllnessInjury == true).Sum(x => x.Count),
                            grpFourMonthItems.Where(x => x.IllnessInjury == true).Sum(x => x.Count),
                            grpMoreThanFourMonthItems.Where(x => x.IllnessInjury == true).Sum(x => x.Count)
                        },
                        Name = Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury,
                    },
                    new PendingForEndorsementByPILineChartModel
                    {
                        Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.FireExplosion,
                        Data = new List<int>
                        {
                            grpOneMonthItems.Where(x => x.FireExplosion == true).Sum(x => x.Count),
                            grpTwoMonthItems.Where(x => x.FireExplosion == true).Sum(x => x.Count),
                            grpThreeMonthItems.Where(x => x.FireExplosion == true).Sum(x => x.Count),
                            grpFourMonthItems.Where(x => x.FireExplosion == true).Sum(x => x.Count),
                            grpMoreThanFourMonthItems.Where(x => x.FireExplosion == true).Sum(x => x.Count)
                        },
                        Name = Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion,
                    },
                    new PendingForEndorsementByPILineChartModel
                    {
                        Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.LossOfPrimaryContainment,
                        Data = new List<int>
                        {
                            grpOneMonthItems.Where(x => x.Lopc == true).Sum(x => x.Count),
                            grpTwoMonthItems.Where(x => x.Lopc == true).Sum(x => x.Count),
                            grpThreeMonthItems.Where(x => x.Lopc == true).Sum(x => x.Count),
                            grpFourMonthItems.Where(x => x.Lopc == true).Sum(x => x.Count),
                            grpMoreThanFourMonthItems.Where(x => x.Lopc == true).Sum(x => x.Count)
                        },
                        Name = Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort,
                    },
                    new PendingForEndorsementByPILineChartModel
                    {
                        Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.NonPotentialIncidents,
                        Data = new List<int>
                        {
                            grpOneMonthItems.Where(x => x.IllnessInjury != true && x.FireExplosion != true && x.Lopc != true).Sum(x => x.Count),
                            grpTwoMonthItems.Where(x => x.IllnessInjury != true && x.FireExplosion != true && x.Lopc != true).Sum(x => x.Count),
                            grpThreeMonthItems.Where(x => x.IllnessInjury != true && x.FireExplosion != true && x.Lopc != true).Sum(x => x.Count),
                            grpFourMonthItems.Where(x => x.IllnessInjury != true && x.FireExplosion != true && x.Lopc != true).Sum(x => x.Count),
                            grpMoreThanFourMonthItems.Where(x => x.IllnessInjury != true && x.FireExplosion != true && x.Lopc != true).Sum(x => x.Count)
                        },
                        Name = Constant.UAUCInsight.PotentialIncidentCategory.NonPotentialIncidents,
                    }
                },
                Labels = new List<string>() { "0-30 DAYS", "31-60 DAYS", "61-90 DAYS", "91-120 DAYS", ">120 DAYS" },
                LineItem = new PendingForEndorsementByPILineChartModel()
                {
                    Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.TotalUC,
                    Data = new List<int>
                    {
                        grpOneMonthItems.Sum(x => x.Count),
                        grpTwoMonthItems.Sum(x => x.Count),
                        grpThreeMonthItems.Sum(x => x.Count),
                        grpFourMonthItems.Sum(x => x.Count),
                        grpMoreThanFourMonthItems.Sum(x => x.Count)
                    },
                    Name = Constant.UAUCInsight.PotentialIncidentCategory.TotalUC
                }
            };

            #region Fake Data
            //var result = new PendingForEndorsementByPotentialIncidentColumnLineChartViewModel()
            //{
            //    Total = 333,
            //    Items = new List<PendingForEndorsementByPotentialIncidentColumnLineChartModel>()
            //    {
            //        new PendingForEndorsementByPotentialIncidentColumnLineChartModel
            //        {
            //            Color = "#1c2c73",
            //            Data = new List<int>{ 3, 0, 1, 0, 12 },
            //            Name = "Illness/Injury"
            //        },
            //        new PendingForEndorsementByPotentialIncidentColumnLineChartModel
            //        {
            //            Color = "#00a19c",
            //            Data = new List<int>{ 10, 4, 7, 0, 4 },
            //            Name = "Fire/Explosion"
            //        },
            //        new PendingForEndorsementByPotentialIncidentColumnLineChartModel
            //        {
            //            Color = "#c9d2fb",
            //            Data = new List<int>{ 5, 3, 8, 12, 0 },
            //            Name = "LOPC"
            //        },
            //        new PendingForEndorsementByPotentialIncidentColumnLineChartModel
            //        {
            //            Color = "#7985cb",
            //            Data = new List<int>{ 3, 0, 4, 12, 6 },
            //            Name = "Others"
            //        }
            //    },
            //    Labels = new List<string>() { "0-30 DAYS", "31-60 DAYS", "61-90 DAYS", "91-120 DAYS", ">120 DAYS" },
            //    LineItem = new PendingForEndorsementByPotentialIncidentColumnLineChartModel()
            //    {
            //        Color = "#a7caf6",
            //        Data = new List<int> { 21, 7, 22, 24, 22 },
            //        Name = "Total"
            //    }
            //};
            #endregion

            return result;
        }
    }
}
