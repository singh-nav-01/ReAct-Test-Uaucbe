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
//    public class GetPotentialIncidentHazardHandler : BaseInsightDashboardHandler, ICommandHandler<GetPotentialIncidentHazardCommand, HazardPotentialIncidentViewModel>
//    {
//        public GetPotentialIncidentHazardHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<HazardPotentialIncidentViewModel> ExecuteAsync(GetPotentialIncidentHazardCommand request)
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

//                    IllnessInjury = d.UAUCReport.Analytic.IllnessInjury,
//                    FireExplosion = d.UAUCReport.Analytic.FireExplosion,
//                    Lopc = d.UAUCReport.Analytic.Lopc,

//                    IsHideForUAUC = d.UAUCReport.Location.IsHideForUAUC,
//                    LocationId = d.UAUCReport.LocationId,
//                    OpuId = d.UAUCReport.MDEnterpriseId,
//                    BuId = d.UAUCReport.BuId,

//                    FireCategory = d.UAUCReport.UAUCAnalyticSubcategory.FireCategory,
//                    FireCauses = d.UAUCReport.UAUCAnalyticSubcategory.FireCauses,
//                    LopcCategory = d.UAUCReport.UAUCAnalyticSubcategory.LopcCategory,
//                    LopcSubcategories = d.UAUCReport.UAUCAnalyticSubcategory.LopcSubcategories
//                });

//            query = query.Where(x => x.HazardClassification == Constant.UAUC.HazardClassification.UnsafeAct
//                || x.HazardClassification == Constant.UAUC.HazardClassification.UnsafeCondition);

//            switch (request.Category)
//            {
//                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
//                    query = query.Where(x => x.IllnessInjury == true);
//                    break;
//                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
//                    {
//                        query = query.Where(x => x.FireExplosion == true);
//                        if (!string.IsNullOrEmpty(request.PotentialIncidentSubCategory))
//                        {
//                            query = query.Where(x => x.FireCategory == request.PotentialIncidentSubCategory);
//                        }
//                        switch (request.SubCategory)
//                        {
//                            case Constant.UAUCInsight.PIFireExplosionSubCategory.FireCategory:
//                                query = query.Where(x => x.FireCategory == request.SubCategoryName);
//                                break;
//                            case Constant.UAUCInsight.PIFireExplosionSubCategory.FireCauses:
//                                query = query.Where(x => x.FireCauses == request.SubCategoryName);
//                                break;
//                        }
//                        break;
//                    }
//                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
//                    {
//                        query = query.Where(x => x.Lopc == true);

//                        switch (request.PotentialIncidentSubCategory)
//                        {
//                            case Constant.UAUCInsight.PotentialIncidentSubCategory.SlightLOPC:
//                                query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.AlreadyLOPC);
//                                break;
//                            case Constant.UAUCInsight.PotentialIncidentSubCategory.PotentialLOPC:
//                                query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.PotentialLOPC);
//                                break;
//                            case Constant.UAUCInsight.PotentialIncidentSubCategory.Others:
//                                query = query.Where(x => string.IsNullOrEmpty(x.LopcCategory));
//                                break;
//                        }
//                        switch (request.SubCategory)
//                        {
//                            case Constant.UAUCInsight.PotentialIncidentSubCategory.SlightLOPC:
//                                query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.AlreadyLOPC);
//                                break;
//                            case Constant.UAUCInsight.PotentialIncidentSubCategory.PotentialLOPC:
//                                query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.PotentialLOPC);
//                                break;
//                        }
//                        if (!string.IsNullOrEmpty(request.SubCategoryName))
//                            query = query.Where(x => x.LopcSubcategories == request.SubCategoryName);
//                        break;
//                    }
//            }

//            if (request.OrganizationId != null)
//            {
//                switch (request.TabName)
//                {
//                    case Constant.UAUCInsight.TabName.CORPORATION:
//                        query = query.Where(d => d.BuId == request.OrganizationId);
//                        break;
//                    case Constant.UAUCInsight.TabName.BU:
//                        query = query.Where(d => d.OpuId == request.OrganizationId);
//                        break;
//                    case Constant.UAUCInsight.TabName.OPU:
//                        var leafLocationIds = request.ChildLocations.Where(x => x.Id == request.OrganizationId).SelectMany(x => x.LeafLocationIds);
//                        if (leafLocationIds.Any())
//                            query = query.Where(d => d.LocationId == request.OrganizationId || leafLocationIds.Contains(d.LocationId.Value));
//                        else
//                            query = query.Where(d => d.LocationId == request.OrganizationId);
//                        break;
//                }
//            }

//            query = this.ApplyFilter(query, request);

//            var result = new HazardPotentialIncidentViewModel();
//            result.Items = query.GroupBy(d => new { d.ParentChecklistId, d.ParentChecklistName, d.HazardClassification })
//                .Select(grp => new HazardPotentialIncidentModel
//                {
//                    Id = grp.Key.ParentChecklistId,
//                    Name = grp.Key.ParentChecklistName,
//                    HazardClassification = grp.Key.HazardClassification,
//                    Value = grp.Select(d => d.ReportId).Distinct().Count()
//                })
//                .OrderByDescending(d => d.Value)
//                .Take(request.Top)
//                .ToList();

//            return result;
//        }
//    }
//}
