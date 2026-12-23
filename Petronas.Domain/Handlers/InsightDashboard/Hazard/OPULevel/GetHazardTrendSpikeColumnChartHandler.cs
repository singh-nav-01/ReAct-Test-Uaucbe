using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetHazardTrendSpikeColumnChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetHazardTrendSpikeColumnChartCommand, HazardTrendSpikeColumnChartViewModel>
    {
        public GetHazardTrendSpikeColumnChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<HazardTrendSpikeColumnChartViewModel> ExecuteAsync(GetHazardTrendSpikeColumnChartCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCAnalyticTSRepository.GetQuery(x => x.ParentChecklistId == request.ParentChecklistId)
                .Select(d => new UAUCInsightTrendSpikeDto
                {
                    ObservationDateTime = d.Date,
                    TrendSpikesType = d.TrendSpikesType,
                    ParentChecklistId = d.ParentChecklistId,
                    OpuId = d.OpuId,
                    LocationId = d.LocationId,
                    UAUCCount = d.UAUCCount
                });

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
            if (request.OpuLeafIds.Any())
            {
                query = query.Where(d => request.OpuLeafIds.Contains(d.OpuId));
            }
            if (request.LocationId != null)
            {
                query = query.Where(d => d.LocationId == request.LocationId);
            }
            if (request.ParentChecklistId != null)
            {
                query = query.Where(d => d.ParentChecklistId == request.ParentChecklistId);
            }

            var groupItems = query.GroupBy(d => new { d.ObservationDateTime, d.TrendSpikesType })
                .Select(grp => new
                {
                    ObservationDateTime = grp.Key.ObservationDateTime,
                    TrendSpikesType = grp.Key.TrendSpikesType,
                    Count = grp.Sum(d => d.UAUCCount)
                })
                .ToList();

            var result = new HazardTrendSpikeColumnChartViewModel();
            foreach (var firstDay in DateTimeHelper.EachMonth(request.StartDate.Value, request.EndDate.Value))
            {
                var trendModel = new HazardTrendSpikeColumnChartModel();
                trendModel.Label = firstDay.ToString(Constant.UAUCInsight.YearDateMonthFormat);
                var lastDay = new DateTime(firstDay.Year, firstDay.Month, 1).AddMonths(1).AddDays(-1);
                if (lastDay > request.EndDate.Value)
                    lastDay = request.EndDate.Value;

                foreach (var dt in DateTimeHelper.EachDay(firstDay, lastDay))
                {
                    var item = groupItems.FirstOrDefault(x => dt == x.ObservationDateTime.Value.Date);
                    if (item != null)
                    {
                        var chartItem = new HazardTrendSpikeColumnChartChartItem
                        {
                            Date = dt.ToString(Constant.UAUCInsight.DateFormat),
                        };

                        switch (item.TrendSpikesType)
                        {
                            case Constant.UAUCInsight.TrendSpikesName.UsualTrend:
                                chartItem.Category = Constant.UAUCInsight.TrendSpikesName.UsualTrend;
                                chartItem.Color = Constant.UAUCInsight.TrendSpikesNameColor.UsualTrend;
                                chartItem.Count = item.Count;
                                break;
                            case Constant.UAUCInsight.TrendSpikesName.Anomaly:
                                chartItem.Category = Constant.UAUCInsight.TrendSpikesName.Anomaly;
                                chartItem.Color = Constant.UAUCInsight.TrendSpikesNameColor.Anomaly;
                                chartItem.Count = item.Count;
                                break;
                            case Constant.UAUCInsight.TrendSpikesName.TopAnomaly:
                                chartItem.Category = Constant.UAUCInsight.TrendSpikesName.TopAnomaly;
                                chartItem.Color = Constant.UAUCInsight.TrendSpikesNameColor.TopAnomaly;
                                chartItem.Count = item.Count;
                                break;
                        }

                        trendModel.TrendSpikeColumnChartItems.Add(chartItem);
                    }
                }

                result.TrendSpikeData.Add(trendModel);
            }

            return result;
        }
    }
}
