//using Petronas.Core.Command;
//using Petronas.Core.Common;
//using Petronas.Core.Helpers;
//using Petronas.Data.Infrastructure;
//using Petronas.Data.Managers;
//using Petronas.Domain.Commands;
//using Petronas.Domain.ViewModel;
//using System;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Petronas.Domain.Handlers
//{
//    public class GetRateOfClosureHandler : BaseInsightDashboardHandler, ICommandHandler<GetRateOfClosureCommand, RateOfClosureViewModel>
//    {
//        public GetRateOfClosureHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
//            base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<RateOfClosureViewModel> ExecuteAsync(GetRateOfClosureCommand request)
//        {
//            await UpdateHierachyToRequestAsync(request);

//            var query = unitOfWork.UAUCAnalyticROCRepository.GetQuery()
//                .Select(d => new
//                {
//                    d.InsertedDateDaily,
//                    d.IsActionTaken,
//                    d.UAUCDailyClosedReport,

//                    d.LocationId
//                });

//            #region Filter
//            if (request.StartDate != null)
//            {
//                var startDate = request.StartDate.Value.Date;
//                query = query.Where(d => d.InsertedDateDaily >= startDate);
//            }
//            if (request.EndDate != null)
//            {
//                var endDate = request.EndDate.Value.Date.AddDays(1).AddSeconds(-1);
//                query = query.Where(d => d.InsertedDateDaily <= endDate);
//            }


//            if (request.LocationLeafIds.Any())
//                query = query.Where(d => d.LocationId == request.LocationId || request.LocationLeafIds.Contains(d.LocationId.Value));
//            else
//                query = query.Where(d => d.LocationId == request.LocationId);

//            #endregion

//            var queryResult = query.ToList();

//            var fromDate = request.StartDate.Value;
//            if (request.EndDate != null && request.StartDate != null
//                && (request.EndDate - request.StartDate).Value.Days > 6)
//            {
//                fromDate = request.EndDate.Value.Date.AddDays(-6);
//            }

//            var totalSpanDays = Math.Round((request.EndDate.Value.Date.AddDays(1).AddSeconds(-1) - request.StartDate).Value.TotalDays);
//            var totalOfRocReport = queryResult.Where(d => d.UAUCDailyClosedReport != null).Sum(d => d.UAUCDailyClosedReport.Value);
//            var result = new RateOfClosureViewModel()
//            {
//                Total = totalOfRocReport,
//                Average = Math.Round(totalOfRocReport / totalSpanDays, 0), // Have 2 types. So must divide 2
//            };

//            var rocActionItem = new RateOfClosureModel()
//            {
//                Name = Constant.UAUCInsight.RateOfClosure.RateOfClosureForUcWithActionItem,
//                Color = Constant.UAUCInsight.RateOfClosureColor.RateOfClosureForUcWithActionItem,
//            };
//            var rocWithoutActionItem = new RateOfClosureModel()
//            {
//                Name = Constant.UAUCInsight.RateOfClosure.RateOfClosureForUcWithoutActionItem,
//                Color = Constant.UAUCInsight.RateOfClosureColor.RateOfClosureForUcWithoutActionItem,
//            };

//            foreach (var dt in DateTimeHelper.EachDay(fromDate, request.EndDate.Value))
//            {
//                result.Labels.Add(dt.ToString(Constant.UAUCInsight.DateMonthFormat));
//                var dataRocActionItem = queryResult.Where(d => d.InsertedDateDaily == dt
//                                    && d.IsActionTaken
//                                    && d.UAUCDailyClosedReport != null)
//                                    .Sum(x => x.UAUCDailyClosedReport.Value);

//                var datarocWithoutActionItem = queryResult.Where(d => d.InsertedDateDaily == dt
//                                    && !d.IsActionTaken
//                                    && d.UAUCDailyClosedReport != null)
//                                    .Sum(x => x.UAUCDailyClosedReport.Value);

//                rocActionItem.Data.Add(dataRocActionItem);
//                rocWithoutActionItem.Data.Add(datarocWithoutActionItem);
//            }
//            result.Items.Add(rocActionItem);
//            result.Items.Add(rocWithoutActionItem);

//            #region Fake Data
//            //var result = new RateOfClosureViewModel
//            //{
//            //    Total = 30,
//            //    Average = 6,
//            //    Labels = new List<string>() { "1MAY", "2MAY", "3MAY", "4MAY", "5MAY", "6MAY", "7MAY" },
//            //    Items = new List<RateOfClosureModel>
//            //    {
//            //        new RateOfClosureModel
//            //        {
//            //            Name="Rate of Closure for UC with Action Item",
//            //            Color = "#00a19c",
//            //            Data = new List<int>(){ 1, 4, 3, 5, 2, 0, 6 }
//            //        },

//            //        new RateOfClosureModel
//            //        {
//            //            Name="Rate of Closure for UC without Action Item",
//            //            Color = "#763f98",
//            //            Data = new List<int>(){ 3, 4, 2, 9, 7, 8, 1 }
//            //        }
//            //    }
//            //};
//            #endregion

//            return result;
//        }
//    }
//}