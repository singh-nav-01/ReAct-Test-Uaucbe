using Petronas.Core.Command;
using Petronas.Core.Common;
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
    public class GetHazardRiskCalculationHandler : BaseInsightDashboardHandler, ICommandHandler<GetHazardRiskCalculationCommand, HazardRiskCalculationViewModel>
    {
        public GetHazardRiskCalculationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<HazardRiskCalculationViewModel> ExecuteAsync(GetHazardRiskCalculationCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCAnalyticRiskRepository.GetQuery()
                .Select(risk => new RiskCalculationModel
                {
                    OpuId = risk.OpuId,
                    LocationId = risk.LocationId,
                    Date = risk.Date,
                    Count = risk.Count,
                    Day30MA = risk.Day30MA,
                    Day30STD = risk.Day30STD,
                    LowerBand = risk.LowerBand,
                    UpperBand = risk.UpperBand,
                    Change = risk.Change,
                    Above = risk.Above,
                    High = risk.High,
                    Risk = risk.Risk,
                    ChecklistName = risk.Checklist.Name,
                    ParentChecklistName = risk.Checklist.Parent.Name,
                });

            if (request.OpuLeafIds.Any())
                query = query.Where(d => request.OpuLeafIds.Contains(d.OpuId));
            if (request.LocationLeafIds.Any())
                query = query.Where(d => d.LocationId == request.LocationId || request.LocationLeafIds.Contains(d.LocationId.Value));
            else
                query = query.Where(d => d.LocationId == request.LocationId);

            if (!string.IsNullOrEmpty(request.ParentChecklistName))
                query = query.Where(x => x.ChecklistName == request.ParentChecklistName || x.ParentChecklistName == request.ParentChecklistName);

            // Filter 60 days from today
            var last2Month = DateTime.Today.AddMonths(-2);
            query = query.Where(d => d.Date >= last2Month);

            var rcItems = query.OrderBy(x => x.Date).ToList();
            var result = new HazardRiskCalculationViewModel()
            {
                BaseCount = Convert.ToInt32(rcItems.Where(x => x.Day30MA.HasValue).Sum(x => x.Day30MA.Value)),
                Stretch1Count = Convert.ToInt32(rcItems.Where(x => x.LowerBand.HasValue).Sum(x => x.LowerBand.Value)),
                Stretch2Count = Convert.ToInt32(rcItems.Where(x => x.UpperBand.HasValue).Sum(x => x.UpperBand.Value)),
            };

            var days = rcItems.Select(x => x.Date).Distinct().OrderBy(x => x).ToList();
            foreach (var date in days)
            {
                result.Labels.Add(date.ToString(Constant.UAUCInsight.DateMonthFormat));
            }

            #region Get Chart Data
            // Line chart
            var lineItems = new List<RiskCalculationLineItem>();
            var baseItem = new RiskCalculationLineItem
            {
                Type = "line",
                Name = Constant.UAUCInsight.RiskCaculationType.Base,
                Color = Constant.UAUCInsight.RiskCaculationTypeColor.Base,
            };
            var stretch1 = new RiskCalculationLineItem
            {
                Type = "line",
                Name = Constant.UAUCInsight.RiskCaculationType.Stretch1,
                Color = Constant.UAUCInsight.RiskCaculationTypeColor.Stretch1,
            };
            var stretch2 = new RiskCalculationLineItem
            {
                Type = "line",
                Name = Constant.UAUCInsight.RiskCaculationType.Stretch2,
                Color = Constant.UAUCInsight.RiskCaculationTypeColor.Stretch2,
            };

            // Column Chart
            int? previousCountTotal = null;
            var columnItem = new RiskCalculationColumnItem();
            columnItem.Name = "UAUC Count";
            columnItem.Type = "column";

            var dataList = new List<RiskCalculationColumnData>();
            foreach (var day in days)
            {
                var data = new RiskCalculationColumnData();
                var item = rcItems.Where(x => x.Date == day);
                var countTotal = item.Where(x => x.Count.HasValue).Sum(x => x.Count);
                var stretch1Total = item.Where(x => x.LowerBand.HasValue).Sum(x => x.LowerBand.Value);
                var isStretch1Exist = item.Where(x => x.LowerBand.HasValue).Any();
                var stretch2Total = item.Where(x => x.UpperBand.HasValue).Sum(x => x.UpperBand.Value);
                var baseTotal = item.Where(x => x.Day30MA.HasValue).Sum(x => x.Day30MA.Value);
                if (countTotal != null)
                {
                    data.Value = countTotal.Value;
                    if (isStretch1Exist)
                    {
                        if (data.Value < stretch1Total && previousCountTotal.HasValue && data.Value > previousCountTotal.Value)
                            data.Color = Constant.UAUCInsight.RiskCalculationColor.IncreasedNumber;
                        else if (data.Value > stretch1Total)
                            data.Color = Constant.UAUCInsight.RiskCalculationColor.MoreThanStretch1;
                        else
                            data.Color = Constant.UAUCInsight.RiskCalculationColor.NormalNumber;
                    }
                    else
                    {
                        if (previousCountTotal.HasValue && data.Value > previousCountTotal.Value)
                            data.Color = Constant.UAUCInsight.RiskCalculationColor.IncreasedNumber;
                        else
                            data.Color = Constant.UAUCInsight.RiskCalculationColor.NormalNumber;
                    };
                }

                // Line Chart
                baseItem.Data.Add(Convert.ToInt32(baseTotal));
                stretch1.Data.Add(Convert.ToInt32(stretch1Total));
                stretch2.Data.Add(Convert.ToInt32(stretch2Total));

                dataList.Add(data);
                previousCountTotal = countTotal;

            }
            columnItem.Data = dataList;
            //columnItems.Add(columnItem);

            lineItems.Add(baseItem);
            lineItems.Add(stretch1);
            lineItems.Add(stretch2);
            #endregion

            result.ColumnItems = columnItem;
            result.LineItems = lineItems;

            #region Fake data
            //var result = new HazardRiskCalculationViewModel()
            //{
            //    BaseCount = 65,
            //    Stretch1Count = 39,
            //    Stretch2Count = 30,
            //    Labels = new List<string>() { "1 MAY", "2 MAY", "3 MAY", "4 MAY", "5 MAY", "6 MAY", "7 MAY", "8 MAY", "9 MAY", "10 MAY", "11 MAY", "12 MAY", "13 MAY", "14 MAY", "15 MAY" },
            //    ColumnItems = FakeColumnItems(),
            //    LineItems = FakeLineItems()
            //};
            #endregion

            return result;
        }
    }
}

