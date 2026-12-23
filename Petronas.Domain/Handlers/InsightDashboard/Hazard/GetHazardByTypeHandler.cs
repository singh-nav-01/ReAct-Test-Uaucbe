//using Petronas.Core.Command;
//using Petronas.Data.Infrastructure;
//using Petronas.Data.Managers;
//using Petronas.Domain.Commands;
//using Petronas.Domain.Models;
//using Petronas.Domain.ViewModel;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Petronas.Domain.Handlers
//{
//    public class GetHazardByTypeHandler : BaseInsightDashboardHandler, ICommandHandler<GetHazardByTypeCommand, HazardByTypeViewModel>
//    {
//        public GetHazardByTypeHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
//            base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<HazardByTypeViewModel> ExecuteAsync(GetHazardByTypeCommand request)
//        {
//            await this.UpdateHierachyToRequestAsync(request);

//            var query = unitOfWork.UAUCReportChecklistRepository.GetQuery()
//                .Select(d => new UAUCInsightDto()
//                {
//                    ParentChecklistId = d.ParentChecklistId,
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

//            query = query.Where(d => d.HazardClassification == request.HazardClassification);
//            query = this.ApplyFilter(query, request);

//            var groupQueryDataItems = query.GroupBy(d => new { d.ParentChecklistId, d.ParentChecklistName })
//                .Select(gr => new HazardByTypeModel()
//                {
//                    ParentChecklistId = gr.Key.ParentChecklistId,
//                    Name = gr.Key.ParentChecklistName,
//                    Value = gr.Select(d => d.ReportId).Distinct().Count()
//                });

//            var result = new HazardByTypeViewModel()
//            {
//                TotalCount = groupQueryDataItems.Count()
//            };

//            groupQueryDataItems = groupQueryDataItems.OrderByDescending(d => d.Value);
//            if (request.Top != null)
//                groupQueryDataItems = groupQueryDataItems.Take(request.Top.Value);

//            result.Items = groupQueryDataItems.ToList();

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

//            //var lstHazardModel = new List<HazardByTypeModel>();
//            //foreach (var categoryItem in categoryItems)
//            //{
//            //    var hazardModel = new HazardByTypeModel()
//            //    {
//            //        Name = categoryItem.Name,
//            //    };
//            //    hazardModel.Value = groupDataItems.Where(d => d.ChecklistId == categoryItem.Id || d.ParentChecklistId == categoryItem.Id).Sum(d => d.Value);

//            //    lstHazardModel.Add(hazardModel);
//            //}
//            //var lstQueryHazardModel = lstHazardModel.AsEnumerable();
//            //lstQueryHazardModel = lstQueryHazardModel.Where(d => d.Value > 0);
//            //result.TotalCount = lstQueryHazardModel.Count();

//            //lstQueryHazardModel = lstQueryHazardModel.OrderByDescending(d => d.Value);
//            //if (request.Top != null)
//            //    lstQueryHazardModel = lstQueryHazardModel.Take(request.Top.Value);
//            //result.Items = lstQueryHazardModel.ToList();

//            #region Fake data
//            //var result = new HazardByTypeViewModel()
//            //{
//            //    Items = new List<HazardByTypeModel>()
//            //    {
//            //        new HazardByTypeModel() { Name = "Leaked Equiment", Value = 25 },
//            //        new HazardByTypeModel() { Name = "Scattered/Left object", Value = 17 },
//            //        new HazardByTypeModel() { Name = "Leaked Plug", Value = 13 },
//            //        new HazardByTypeModel() { Name = "Hazard Housekeeping", Value = 10 },
//            //        new HazardByTypeModel() { Name = "Oil Leakage", Value = 8 },
//            //    }
//            //}; 
//            #endregion

//            return result;
//        }
//    }
//}

