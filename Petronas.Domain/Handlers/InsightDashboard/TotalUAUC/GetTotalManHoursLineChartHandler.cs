using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Model;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetTotalManHoursLineChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetTotalManHoursLineChartCommand, TotalManHoursLineChartViewModel>
    {
        public GetTotalManHoursLineChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<TotalManHoursLineChartViewModel> ExecuteAsync(GetTotalManHoursLineChartCommand request)
        {
            if (request.SubBuId != null)
            {
                var organizationTreeData = HierarchyHelper.TryGetOrganizationTree();
                if (organizationTreeData != null)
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
            }

            var query = unitOfWork.SummaryManhourRepository.GetQuery()
                .Select(d => new TotalManHoursModel
                {
                    Month = d.Month,
                    Year = d.Year,
                    OpuId = d.OpuId,
                    BuId = d.BuId,
                    TotalUnsafeAct = d.TotalUnsafeAct,
                    TotalUnsafeCondition = d.TotalUnsafeCondition,
                    TotalSafeAct = d.TotalSafeAct,
                    TotalManhour = d.TotalManhour,
                    UaPer1000Manhours = d.UaPer1000Manhours,
                    UcPer1000Manhours = d.UcPer1000Manhours,
                    SaPer1000Manhours = d.SaPer1000Manhours,

                });
            query = query.Where(d => d.Year == DateTime.Now.Year);

            switch (request.HazardClassification)
            {
                case Constant.UAUC.HazardClassification.UnsafeAct:
                    query = query.Where(d => d.TotalUnsafeAct > 0);
                    break;
                case Constant.UAUC.HazardClassification.UnsafeCondition:
                    query = query.Where(d => d.TotalUnsafeCondition > 0);
                    break;
                case Constant.UAUC.HazardClassification.SafeAct:
                    query = query.Where(d => d.TotalSafeAct > 0);
                    break;
                default:
                    break;
            }

            if (request.BuId != null)
            {
                query = query.Where(d => d.BuId == request.BuId);
            }
            if (request.OpuLeafIds.Any())
            {
                query = query.Where(d => request.OpuLeafIds.Contains(d.OpuId.Value));
            }
            if (request.OpuId != null)
            {
                query = query.Where(d => d.OpuId == request.OpuId);
            }

            var grpDateItems = query.GroupBy(d => d.Month)
                .Select(grp => new
                {
                    Month = grp.Key,

                    TotalUnsafeAct = grp.Select(o => o.TotalUnsafeAct).Sum(),
                    TotalUnsafeCondition = grp.Select(o => o.TotalUnsafeCondition).Sum(),
                    TotalSafeAct = grp.Select(o => o.TotalSafeAct).Sum(),

                    UaPer1000Manhours = grp.Select(o => o.UaPer1000Manhours).Sum(),
                    UcPer1000Manhours = grp.Select(o => o.UcPer1000Manhours).Sum(),
                    SaPer1000Manhours = grp.Select(o => o.SaPer1000Manhours).Sum(),
                })
                .ToList();

            var result = new TotalManHoursLineChartViewModel()
            {
                Total = grpDateItems.Sum(d => d.UaPer1000Manhours) + grpDateItems.Sum(d => d.UcPer1000Manhours) + grpDateItems.Sum(d => d.SaPer1000Manhours)
            };

            DateTime firstDay = new DateTime(DateTime.Now.Year, 1, 1);
            DateTime lastDay = new DateTime(DateTime.Now.Year, 12, 31);
            var currentMonth = DateTime.Now.Month;
            foreach (var dt in DateTimeHelper.EachMonth(firstDay, lastDay))
            {
                result.Labels.Add(dt.ToString(Constant.UAUCInsight.MonthFormat).ToUpper());
            }

            #region UnsafeAct
            var unsafeActItem = new TotalManHoursLineChartModel
            {
                Name = Constant.UAUC.HazardClassification.UnsafeAct,
                Color = Constant.UAUCInsight.HazardClassificationColor.UnsafeAct
            };

            foreach (var dt in DateTimeHelper.EachMonth(firstDay, lastDay))
            {
                var uaucChartItem = new TotalManHoursLineChartItem()
                {
                    Type = Constant.UAUC.HazardClassification.UnsafeAct,
                    Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                    Manhours1000 = grpDateItems.Where(d => d.Month == dt.Month).Sum(d => d.UaPer1000Manhours).Value,
                    CountUauc = grpDateItems.Where(d => d.Month == dt.Month).Sum(d => d.TotalUnsafeAct),
                };
                if (dt.Month > currentMonth)
                {
                    uaucChartItem.Manhours1000 = null;
                    uaucChartItem.CountUauc = null;
                }

                unsafeActItem.Data.Add(uaucChartItem);
            }

            result.Items.Add(unsafeActItem);
            #endregion

            #region UnsafeCondition
            var unsafeConditionItem = new TotalManHoursLineChartModel
            {
                Name = Constant.UAUC.HazardClassification.UnsafeCondition,
                Color = Constant.UAUCInsight.HazardClassificationColor.UnsafeCondition
            };

            foreach (var dt in DateTimeHelper.EachMonth(firstDay, lastDay))
            {
                var uaucChartItem = new TotalManHoursLineChartItem()
                {
                    Type = Constant.UAUC.HazardClassification.UnsafeCondition,
                    Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                    Manhours1000 = grpDateItems.Where(d => d.Month == dt.Month).Sum(d => d.UcPer1000Manhours).Value,
                    CountUauc = grpDateItems.Where(d => d.Month == dt.Month).Sum(d => d.TotalUnsafeCondition),
                };
                if (dt.Month > currentMonth)
                {
                    uaucChartItem.Manhours1000 = null;
                    uaucChartItem.CountUauc = null;
                }

                unsafeConditionItem.Data.Add(uaucChartItem);
            }

            result.Items.Add(unsafeConditionItem);
            #endregion

            #region SafeAct
            var safeActItem = new TotalManHoursLineChartModel
            {
                Name = Constant.UAUC.HazardClassification.SafeAct,
                Color = Constant.UAUCInsight.HazardClassificationColor.SafeAct
            };

            foreach (var dt in DateTimeHelper.EachMonth(firstDay, lastDay))
            {
                var uaucChartItem = new TotalManHoursLineChartItem()
                {
                    Type = Constant.UAUC.HazardClassification.SafeAct,
                    Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                    Manhours1000 = grpDateItems.Where(d => d.Month == dt.Month).Sum(d => d.SaPer1000Manhours).Value,
                    CountUauc = grpDateItems.Where(d => d.Month == dt.Month).Sum(d => d.TotalSafeAct),
                };
                if (dt.Month > currentMonth)
                {
                    uaucChartItem.Manhours1000 = null;
                    uaucChartItem.CountUauc = null;
                }

                safeActItem.Data.Add(uaucChartItem);
            }

            result.Items.Add(safeActItem);
            #endregion

            #region Fake Data
            //#region Fake Data
            //var result = new TotalManHoursLineChartViewModel()
            //{
            //    Total = 1365
            //};
            //var manHoursItem = new TotalManHoursLineChartModel
            //{
            //    Name = "Man-Hours",
            //    Color = "#6a99d1"
            //};
            //request.StartDate = DateTime.ParseExact("2020-05-14 00:00:00", "yyyy-MM-dd HH:mm:ss",
            //                           System.Globalization.CultureInfo.InvariantCulture);
            //request.EndDate = DateTime.ParseExact("2020-05-20 00:00:00", "yyyy-MM-dd HH:mm:ss",
            //                           System.Globalization.CultureInfo.InvariantCulture);
            //foreach (var dt in DateTimeHelper.EachDay(firstDay, lastDay))
            //{
            //    result.Labels.Add(dt.ToString(Constant.UAUCInsight.DateMonthFormat));
            //}
            ////Random random = new Random();
            ////foreach (var dt in DateTimeHelper.EachDay(firstDay, lastDay))
            ////{
            ////    var manHoursChartItem = new TotalManHoursLineChartItem()
            ////    {
            ////        Type = "Man Hours",
            ////        Date = dt.ToString(Constant.UAUCInsight.DateFormat),
            ////        Value = random.Next(50,350)
            ////    };

            ////    manHoursItem.Data.Add(manHoursChartItem);
            ////}

            //var item1 = new TotalManHoursLineChartItem()
            //{
            //    Type = "Man Hours",
            //    Date = DateTime.Parse("2020-05-14T00:00:00").ToString(Constant.UAUCInsight.DateFormat),
            //    Value = 200
            //};
            //manHoursItem.Data.Add(item1);

            //var item2 = new TotalManHoursLineChartItem()
            //{
            //    Type = "Man Hours",
            //    Date = DateTime.Parse("2020-05-15T00:00:00").ToString(Constant.UAUCInsight.DateFormat),
            //    Value = 150
            //};
            //manHoursItem.Data.Add(item2);

            //var item3 = new TotalManHoursLineChartItem()
            //{
            //    Type = "Man Hours",
            //    Date = DateTime.Parse("2020-05-16T00:00:00").ToString(Constant.UAUCInsight.DateFormat),
            //    Value = 200
            //};
            //manHoursItem.Data.Add(item3);

            //var item4 = new TotalManHoursLineChartItem()
            //{
            //    Type = "Man Hours",
            //    Date = DateTime.Parse("2020-05-17T00:00:00").ToString(Constant.UAUCInsight.DateFormat),
            //    Value = 220
            //};
            //manHoursItem.Data.Add(item4);

            //var item5 = new TotalManHoursLineChartItem()
            //{
            //    Type = "Man Hours",
            //    Date = DateTime.Parse("2020-05-18T00:00:00").ToString(Constant.UAUCInsight.DateFormat),
            //    Value = 170
            //};
            //manHoursItem.Data.Add(item5);

            //var item6 = new TotalManHoursLineChartItem()
            //{
            //    Type = "Man Hours",
            //    Date = DateTime.Parse("2020-05-19T00:00:00").ToString(Constant.UAUCInsight.DateFormat),
            //    Value = 230
            //};
            //manHoursItem.Data.Add(item6);

            //var item7 = new TotalManHoursLineChartItem()
            //{
            //    Type = "Man Hours",
            //    Date = DateTime.Parse("2020-05-20T00:00:00").ToString(Constant.UAUCInsight.DateFormat),
            //    Value = 200
            //};
            //manHoursItem.Data.Add(item7);

            //result.Items.Add(manHoursItem);
            //#endregion
            #endregion

            return result;
        }
    }
}
