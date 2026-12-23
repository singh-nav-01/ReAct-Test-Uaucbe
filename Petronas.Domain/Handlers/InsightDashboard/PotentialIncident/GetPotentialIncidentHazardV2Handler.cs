using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetPotentialIncidentHazardV2Handler : BaseInsightDashboardHandler, ICommandHandler<GetPotentialIncidentHazardCommand, HazardPotentialIncidentViewModel>
    {
        public GetPotentialIncidentHazardV2Handler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<HazardPotentialIncidentViewModel> ExecuteAsync(GetPotentialIncidentHazardCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.SummaryHazardPotentialIncidentSubcategoryRepository.GetQuery()
                .Select(d => new UAUCInsightV2Dto()
                {
                    ParentChecklistId = d.ParentChecklistId,
                    ParentChecklistName = d.ParentChecklist.Name,
                    HazardClassification = d.HazardClassification,

                    ReportCount = d.ReportCount,
                    ObservationDateTime = d.ObservationDateTime,
                    IsStaff = d.IsStaff,

                    IllnessInjury = d.IllnessInjury,
                    FireExplosion = d.FireExplosion,
                    Lopc = d.Lopc,

                    LocationId = d.LocationId,
                    OpuId = d.OpuId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.OpuPdtId,
                    BuPdtId = d.BuPdtId,

                    FireCategory = d.FireCategory,
                    FireCauses = d.FireCauses,
                    LopcCategory = d.LopcCategory,
                    LopcSubcategories = d.LopcSubcategories,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    AiscObservationSource = null,
                });

            query = this.ApplyFilterV2(query, request);
            query = query.Where(x => x.HazardClassification == Constant.UAUC.HazardClassification.UnsafeAct
                || x.HazardClassification == Constant.UAUC.HazardClassification.UnsafeCondition);

            switch (request.Category)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
                    query = query.Where(x => x.IllnessInjury == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    {
                        query = query.Where(x => x.FireExplosion == true);
                        if (!string.IsNullOrEmpty(request.PotentialIncidentSubCategory))
                        {
                            query = query.Where(x => x.FireCategory == request.PotentialIncidentSubCategory);
                        }
                        switch (request.SubCategory)
                        {
                            case Constant.UAUCInsight.PIFireExplosionSubCategory.FireCategory:
                                query = query.Where(x => x.FireCategory == request.SubCategoryName);
                                break;
                            case Constant.UAUCInsight.PIFireExplosionSubCategory.FireCauses:
                                query = query.Where(x => x.FireCauses == request.SubCategoryName);
                                break;
                        }
                        break;
                    }
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    {
                        query = query.Where(x => x.Lopc == true);

                        switch (request.PotentialIncidentSubCategory)
                        {
                            case Constant.UAUCInsight.PotentialIncidentSubCategory.SlightLOPC:
                                query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.AlreadyLOPC);
                                break;
                            case Constant.UAUCInsight.PotentialIncidentSubCategory.PotentialLOPC:
                                query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.PotentialLOPC);
                                break;
                            case Constant.UAUCInsight.PotentialIncidentSubCategory.Others:
                                query = query.Where(x => string.IsNullOrEmpty(x.LopcCategory));
                                break;
                        }
                        switch (request.SubCategory)
                        {
                            case Constant.UAUCInsight.PotentialIncidentSubCategory.SlightLOPC:
                                query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.AlreadyLOPC);
                                break;
                            case Constant.UAUCInsight.PotentialIncidentSubCategory.PotentialLOPC:
                                query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.PotentialLOPC);
                                break;
                        }
                        if (!string.IsNullOrEmpty(request.SubCategoryName))
                            query = query.Where(x => x.LopcSubcategories == request.SubCategoryName);
                        break;
                    }
            }

            if (request.OrganizationId != null)
            {
                switch (request.TabName)
                {
                    case Constant.UAUCInsight.TabName.CORPORATION:
                        query = query.Where(d => d.BuId == request.OrganizationId);
                        break;
                    case Constant.UAUCInsight.TabName.BU:
                        query = query.Where(d => d.OpuId == request.OrganizationId);
                        break;
                    case Constant.UAUCInsight.TabName.OPU:
                        var leafLocationIds = request.ChildLocations.Where(x => x.Id == request.OrganizationId).SelectMany(x => x.LeafLocationIds);
                        if (leafLocationIds.Any())
                            query = query.Where(d => d.LocationId == request.OrganizationId || leafLocationIds.Contains(d.LocationId.Value));
                        else
                            query = query.Where(d => d.LocationId == request.OrganizationId);
                        break;
                }
            }

            var result = new HazardPotentialIncidentViewModel();
            result.Items = query.GroupBy(d => new { d.ParentChecklistId, d.ParentChecklistName, d.HazardClassification })
                .Select(grp => new HazardPotentialIncidentModel
                {
                    Id = grp.Key.ParentChecklistId,
                    Name = grp.Key.ParentChecklistName,
                    HazardClassification = grp.Key.HazardClassification,
                    Value = grp.Sum(x => x.ReportCount)
                })
                .OrderByDescending(d => d.Value)
                .Take(request.Top)
                .ToList();

            return result;
        }
    }
}
