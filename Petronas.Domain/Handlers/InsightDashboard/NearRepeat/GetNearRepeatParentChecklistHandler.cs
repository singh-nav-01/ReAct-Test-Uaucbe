//using Petronas.Core.Command;
//using Petronas.Core.Common;
//using Petronas.Core.Extensions;
//using Petronas.Data.Infrastructure;
//using Petronas.Data.Managers;
//using Petronas.Domain.Commands;
//using Petronas.Domain.Models;
//using Petronas.Domain.ViewModel;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Petronas.Domain.Handlers
//{
//    public class GetNearRepeatParentChecklistHandler : BaseInsightDashboardHandler, ICommandHandler<GetNearRepeatParentChecklistCommand, NearRepeatParentCheclistViewModel>
//    {
//        public GetNearRepeatParentChecklistHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
//            base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<NearRepeatParentCheclistViewModel> ExecuteAsync(GetNearRepeatParentChecklistCommand request)
//        {
//            await UpdateHierachyToRequestAsync(request);

//            var query = unitOfWork.UAUCReportChecklistRepository.GetQuery(d => d.ParentChecklistId != null)
//                .Select(d => new UAUCInsightDto()
//                {
//                    ParentChecklistId = d.ParentChecklist.Id,
//                    ParentChecklistName = d.ParentChecklist.Name,

//                    ReportId = d.UAUCReportId,
//                    Status = d.UAUCReport.Status,
//                    ObservationDateTime = d.UAUCReport.ObservationDateTime,
//                    Rid = d.UAUCReport.Analytic.Rid,
//                    Duplicate = d.UAUCReport.Analytic.Duplicate,

//                    IsHideForUAUC = d.UAUCReport.Location.IsHideForUAUC,
//                    LocationId = d.UAUCReport.LocationId,
//                    OpuId = d.UAUCReport.MDEnterpriseId,
//                    BuId = d.UAUCReport.BuId,
//                });

//            query = query.Where(d => d.Rid > 0);
//            switch (request.TabName)
//            {
//                case Constant.UAUCInsight.TabName.CORPORATION:
//                case Constant.UAUCInsight.TabName.BU:
//                    query = query.Where(d => d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.NearRepeat);
//                    break;
//                case Constant.UAUCInsight.TabName.OPU:
//                    break;
//                default:
//                    break;
//            }

//            query = this.ApplyFilter(query, request, false);
//            var result = new NearRepeatParentCheclistViewModel();
//            var groupDataItems = query.GroupBy(d => new { d.ParentChecklistName, d.ParentChecklistId })
//                .Select(gr => new BaseChartViewModel()
//                {
//                    Id = gr.Key.ParentChecklistId.Value,
//                    Name = gr.Key.ParentChecklistName,
//                    Value = gr.Select(d => d.ReportId).Distinct().Count()
//                })
//                .OrderByDescending(d => d.Value)
//                .ToList();

//            result.Items = groupDataItems.SplitList(request.Top);

//            //var listParentChecklistId = groupDataItems.Where(d => d.ParentChecklistId != null)
//            //    .Select(d => d.ParentChecklistId.Value);
//            //var listChecklistId = groupDataItems.Where(d => d.ParentChecklistId == null)
//            //    .Select(d => d.ChecklistId);
//            //var lstUnionCategoryId = listParentChecklistId.Union(listChecklistId).ToList();

//            //// Get Root Checklist
//            //var categoryItems = unitOfWork.MDCheckListRepository.GetQuery(d => d.ParentId == null && lstUnionCategoryId.Contains(d.Id))
//            //    .Select(d => new
//            //    {
//            //        Id = d.Id,
//            //        Name = d.Name,
//            //    })
//            //    .ToList();

//            //var lstChartModel = new List<BaseChartViewModel>();
//            //foreach (var categoryItem in categoryItems)
//            //{
//            //    var chartViewModel = new BaseChartViewModel()
//            //    {
//            //        Name = categoryItem.Name,
//            //    };
//            //    chartViewModel.Value = groupDataItems.Where(d => d.ChecklistId == categoryItem.Id || d.ParentChecklistId == categoryItem.Id).Sum(d => d.Value);

//            //    lstChartModel.Add(chartViewModel);
//            //}

//            //result.Items = lstChartModel.OrderByDescending(d => d.Value).ToList().SplitList(request.Top);

//            #region Fake Data
//            //var result = new NearRepeatColumnChartViewModel
//            //{
//            //    MaxValue = 25,
//            //    Items = new List<List<BaseChartViewModel>>
//            //    {
//            //        new List<BaseChartViewModel>()
//            //        {
//            //            new BaseChartViewModel { Name = "Leaked Equipment", Value = 25 },
//            //            new BaseChartViewModel { Name = "Scattered/Left object", Value = 17 },
//            //            new BaseChartViewModel { Name = "Leaked Plug", Value = 13 },
//            //            new BaseChartViewModel { Name = "Hazard Housekeeping", Value = 10 },
//            //            new BaseChartViewModel { Name = "Oil Leakage", Value = 8 }
//            //        }
//            //    }
//            //};
//            #endregion

//            return result;
//        }
//    }
//}
