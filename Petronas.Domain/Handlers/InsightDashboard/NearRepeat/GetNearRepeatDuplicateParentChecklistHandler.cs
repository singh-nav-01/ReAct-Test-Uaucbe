//using Petronas.Core.Command;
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
//    public class GetNearRepeatDuplicateParentChecklistHandler : BaseInsightDashboardHandler, ICommandHandler<GetNearRepeatDuplicateParentChecklistCommand, NearRepeatDuplicateParentCheclistViewModel>
//    {
//        public GetNearRepeatDuplicateParentChecklistHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
//            base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<NearRepeatDuplicateParentCheclistViewModel> ExecuteAsync(GetNearRepeatDuplicateParentChecklistCommand request)
//        {
//            await UpdateHierachyToRequestAsync(request);

//            var query = unitOfWork.UAUCReportChecklistRepository.GetQuery(d => d.ParentChecklistId != null)
//                .Select(d => new UAUCInsightDto()
//                {
//                    ParentChecklistId = d.ParentChecklistId,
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
//            query = query.Where(d => d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.Duplicate);
//            query = this.ApplyFilter(query, request, false);

//            var result = new NearRepeatDuplicateParentCheclistViewModel();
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

//            #region Fake Data
//            //var result = new NearRepeatDuplicateParentCheclistViewModel
//            //{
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


//            //if (request.BuId != null)
//            //{
//            //    result = new NearRepeatDuplicateParentCheclistViewModel()
//            //    {
//            //        Items = new List<List<BaseChartViewModel>>
//            //        {
//            //            new List<BaseChartViewModel>()
//            //            {
//            //                new BaseChartViewModel { Name = "Leaked Equipment", Value = 13 },
//            //                new BaseChartViewModel { Name = "Scattered/Left object", Value = 5 },
//            //                new BaseChartViewModel { Name = "Leaked Plug", Value = 3 },
//            //                new BaseChartViewModel { Name = "Hazard Housekeeping", Value = 2 },
//            //                new BaseChartViewModel { Name = "Oil Leakage", Value = 1 }
//            //            }
//            //        }
//            //    };
//            //}
//            #endregion

//            return result;
//        }
//    }
//}
