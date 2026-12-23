//using Petronas.Core.Command;
//using Petronas.Core.Common;
//using Petronas.Core.Helpers;
//using Petronas.Data.Infrastructure;
//using Petronas.Data.Managers;
//using Petronas.Domain.Commands;
//using Petronas.Domain.Models;
//using Petronas.Domain.ViewModel;
//using System.Data.Entity.Core.Objects;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Petronas.Domain.Handlers
//{
//    public class GetHazardLineChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetHazardLineChartCommand, HazardLineChartViewModel>
//    {
//        public GetHazardLineChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<HazardLineChartViewModel> ExecuteAsync(GetHazardLineChartCommand request)
//        {
//            await this.UpdateHierachyToRequestAsync(request);

//            var query = unitOfWork.UAUCReportChecklistRepository.GetQuery()
//                 .Select(d => new UAUCInsightDto()
//                 {
//                     ReportId = d.UAUCReportId,
//                     Status = d.UAUCReport.Status,
//                     ObservationDateTime = d.UAUCReport.ObservationDateTime,
//                     ParentChecklistId = d.ParentChecklistId,

//                     IsHideForUAUC = d.UAUCReport.Location.IsHideForUAUC,
//                     LocationId = d.UAUCReport.LocationId,
//                     OpuId = d.UAUCReport.MDEnterpriseId,
//                     BuId = d.UAUCReport.BuId,
//                 });

//            query = this.ApplyFilter(query, request);
//            if (request.ParentChecklistId != null)
//                query = query.Where(x => x.ParentChecklistId == request.ParentChecklistId);

//            var grpDateItems = query.GroupBy(d => EntityFunctions.TruncateTime(d.ObservationDateTime))
//             .Select(grp => new UAUCInsightDateTypeGroupDto()
//             {
//                 Date = grp.Key,
//                 Count = grp.Select(d => d.ReportId).Distinct().Count()
//             })
//             .ToList();

//            var result = new HazardLineChartViewModel()
//            {
//                Total = grpDateItems.Sum(d => d.Count)
//            };

//            foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
//            {
//                result.Labels.Add(dt.ToString(Constant.UAUCInsight.DateMonthFormat));
//            }

//            var item = new LineChartForOpuModel
//            {
//                Color = request.IsMisc ? Constant.DefaultMiscColor : Constant.DefaultColor
//            };

//            foreach (var dt in DateTimeHelper.EachDay(request.StartDate.Value, request.EndDate.Value))
//            {
//                var chartItem = new LineChartForOpuItem()
//                {
//                    Date = dt.ToString(Constant.UAUCInsight.DateFormat),
//                    Value = grpDateItems.Where(d => d.Date.Value.Date == dt).Sum(d => d.Count),
//                };

//                item.Datas.Add(chartItem);
//            }

//            result.Items.Add(item);

//            #region Fake Data

//            //var random = new Random();

//            //var min = 30;
//            //var max = 250;

//            //var result = new HazardLineChartForOpuViewModel
//            //{
//            //    Label = "",
//            //    Total = 228,
//            //    Item = new List<LineChartForOpuModel>
//            //    {
//            //        new LineChartForOpuModel
//            //        {
//            //            Color = "yellow",
//            //            Name = "",
//            //            Datas = new List<LineChartForOpuItem>
//            //            {
//            //                new LineChartForOpuItem() { Value = random.Next(min, max), Type = "PMO", Date = DateTime.Now.ToString("d MMM dddd") },
//            //                new LineChartForOpuItem() { Value = random.Next(min, max), Type = "PMO", Date = DateTime.Now.ToString("d MMM dddd") },
//            //                new LineChartForOpuItem() { Value = random.Next(min, max), Type = "PMO", Date = DateTime.Now.ToString("d MMM dddd") },
//            //            }
//            //        }
//            //    }
//            //};

//            #endregion

//            return result;
//        }
//    }
//}
