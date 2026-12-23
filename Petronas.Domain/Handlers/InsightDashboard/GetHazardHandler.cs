//using Petronas.Core.Command;
//using Petronas.Core.Common;
//using Petronas.Data.Infrastructure;
//using Petronas.Data.Managers;
//using Petronas.Domain.Commands;
//using Petronas.Domain.Models;
//using Petronas.Domain.ViewModel;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Petronas.Domain.Handlers
//{
//    public class GetHazardHandler : BaseInsightDashboardHandler, ICommandHandler<GetHazardCommand, HazardViewModel>
//    {
//        public GetHazardHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
//            base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<HazardViewModel> ExecuteAsync(GetHazardCommand request)
//        {
//            await this.UpdateHierachyToRequestAsync(request);

//            var query = unitOfWork.UAUCReportChecklistRepository.GetQuery()
//                .Select(d => new UAUCInsightDto()
//                {
//                    ParentChecklistName = d.ParentChecklist.Name,
//                    HazardClassification = d.ParentChecklist.Type,

//                    ReportId = d.UAUCReportId,
//                    Status = d.UAUCReport.Status,
//                    ObservationDateTime = d.UAUCReport.ObservationDateTime,

//                    IsHideForUAUC = d.UAUCReport.Location.IsHideForUAUC,
//                    LocationId = d.UAUCReport.LocationId,
//                    OpuId = d.UAUCReport.MDEnterpriseId,
//                    BuId = d.UAUCReport.BuId,
//                });

//            query = query.Where(d => d.HazardClassification == Constant.UAUC.HazardClassification.UnsafeAct
//                || d.HazardClassification == Constant.UAUC.HazardClassification.UnsafeCondition);
//            query = this.ApplyFilter(query, request);

//            var result = new HazardViewModel();

//            result.Items = query.GroupBy(d => new { d.ParentChecklistName, d.HazardClassification })
//                .Select(gr => new HazardModel()
//                {
//                    Name = gr.Key.ParentChecklistName,
//                    HazardClassification = gr.Key.HazardClassification,
//                    Value = gr.Select(d => d.ReportId).Distinct().Count()
//                })
//                .OrderByDescending(d => d.Value)
//                .Take(request.Top)
//                .ToList();

//            //var listParentChecklistId = groupDataItems.Where(d => d.ParentChecklistId != null)
//            //    .Select(d => d.ParentChecklistId.Value);
//            //var listChecklistId = groupDataItems.Where(d => d.ParentChecklistId == null)
//            //    .Select(d => d.ChecklistId);
//            //var lstUnionCategoryId = listParentChecklistId.Union(listChecklistId).ToList();

//            // Get Root Checklist
//            //var categoryItems = unitOfWork.MDCheckListRepository.GetQuery(d => d.ParentId == null && lstUnionCategoryId.Contains(d.Id))
//            //    .Select(d => new
//            //    {
//            //        Id = d.Id,
//            //        Name = d.Name,
//            //        HazardClassification = d.Type
//            //    })
//            //    .ToList();

//            //var lstHazardModel = new List<HazardModel>();
//            //foreach (var categoryItem in categoryItems)
//            //{
//            //    var hazardModel = new HazardModel()
//            //    {
//            //        Name = categoryItem.Name,
//            //        HazardClassification = categoryItem.HazardClassification,
//            //    };
//            //    hazardModel.Value = groupDataItems.Where(d => d.ChecklistId == categoryItem.Id || d.ParentChecklistId == categoryItem.Id).Sum(d => d.Value);

//            //    lstHazardModel.Add(hazardModel);
//            //}
//            //result.Items = lstHazardModel.Where(d => d.Value > 0).OrderByDescending(d => d.Value).Take(request.Top).ToList();

//            #region Fake Data
//            //var result = new HazardViewModel()
//            //{
//            //    MaxValue = 21,
//            //    Items = new HazardModel[]
//            //    {
//            //        new HazardModel() {Name= "Leaked Equipment", Category= "UA", Value= 21 },
//            //        new HazardModel() {Name= "Scatered/Left object", Category= "UC", Value= 17 },
//            //        new HazardModel() {Name= "Leaked Plug", Category= "UA", Value= 15 },
//            //        new HazardModel() {Name= "Hazard Housekeeping", Category= "UC", Value= 15 },
//            //        new HazardModel() {Name= "Oil Leakage", Category= "UC", Value= 15 },
//            //    }
//            //}; 
//            #endregion

//            return result;
//        }
//    }
//}
