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
    public class GetPotentialIncidentLopcPieChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetPotentialIncidentLopcPieChartCommand, PotentialIncidentPieChartViewModel>
    {
        public GetPotentialIncidentLopcPieChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PotentialIncidentPieChartViewModel> ExecuteAsync(GetPotentialIncidentLopcPieChartCommand request)
        {
            await UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                 .Select(d => new UAUCInsightDto()
                 {
                     ReportId = d.Id,
                     Status = d.Status,
                     ObservationDateTime = d.ObservationDateTime,

                     IllnessInjury = d.Analytic.IllnessInjury,
                     FireExplosion = d.Analytic.FireExplosion,
                     Lopc = d.Analytic.Lopc,

                     LopcCategory = d.UAUCAnalyticSubcategory.LopcCategory,
                     FireCategory = d.UAUCAnalyticSubcategory.FireCategory,
                     FireCauses = d.UAUCAnalyticSubcategory.FireCauses,
                     LopcSubcategories = d.UAUCAnalyticSubcategory.LopcSubcategories,

                     LocationId = d.LocationId,
                     OpuId = d.MDEnterpriseId,
                     BuId = d.BuId,
                     LocationPdtId = d.LocationPdtId,
                     OpuPdtId = d.MDEnterprisePdtId,
                     BuPdtId = d.BuPdtId,
                     IsHideForUAUC = d.Location.IsHideForUAUC,
                     IsWFH = d.IsWFH,
                     IsStaff = d.IsStaff,
                     AiscObservationSource = d.AiscObservationSource,
                     IsNearMiss = d.IsNearMiss,

                     CompanyOid = d.CompanyOid,
                     SponsoringDepartmentId = d.SponsoringDepartmentId,
                     SubDepartmentId = d.SubDepartmentId,
                 });

            query = query.Where(d => d.IsNearMiss == false);

            switch (request.Category)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
                    query = query.Where(x => x.IllnessInjury == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    query = query.Where(x => x.FireExplosion == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    query = query.Where(x => x.Lopc == true);
                    break;
            }

            switch (request.PotentialIncidentCategory)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    query = query.Where(d => d.FireExplosion == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    query = query.Where(d => d.Lopc == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
                    query = query.Where(d => d.IllnessInjury == true);
                    break;
                default:
                    break;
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

            query = this.ApplyFilter(query, request);

            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                    break;
                case Constant.UAUCInsight.TabName.BU:
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    if (request.ChildLocationId != null)
                    {
                        var leafLocationIds = request.ChildLocations.Where(x => x.Id == request.ChildLocationId).SelectMany(x => x.LeafLocationIds);
                        if (leafLocationIds.Any())
                            query = query.Where(d => d.LocationId == request.ChildLocationId || leafLocationIds.Contains(d.LocationId.Value));
                        else
                            query = query.Where(d => d.LocationId == request.ChildLocationId);
                    }
                    break;
            }

            var result = new PotentialIncidentPieChartViewModel();

            switch (request.SubCategory)
            {
                case Constant.UAUCInsight.PotentialIncidentSubCategory.SlightLOPC:
                    query = query.Where(d => d.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.AlreadyLOPC);

                    result.Items = query.GroupBy(d => d.LopcSubcategories)
                        .Select(grp => new PotentialIncidentPieChartModel
                        {
                            SubCategory = grp.Key,
                            Value = grp.Select(d => d.ReportId).Distinct().Count()
                        })
                        .ToList();
                    break;

                case Constant.UAUCInsight.PotentialIncidentSubCategory.PotentialLOPC:
                    query = query.Where(d => d.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.PotentialLOPC);

                    result.Items = query.GroupBy(d => d.LopcSubcategories)
                        .Select(grp => new PotentialIncidentPieChartModel
                        {
                            SubCategory = grp.Key,
                            Value = grp.Select(d => d.ReportId).Distinct().Count()
                        })
                        .ToList();
                    break;

                default:
                    break;
            }

            if (result.Items.Any())
            {
                result.Items = result.Items.Where(d => !string.IsNullOrEmpty(d.SubCategory)).ToList();

                // Move Other to end position
                result.Items = result.Items.OrderBy(d => d.SubCategory == Constant.UAUCInsight.PotentialIncidentSubCategory.Others)
                    .OrderBy(d => d.SubCategory)
                    .ThenBy(d => d.Value)
                    .ToList();
            }

            var subCategories = result.Items.Select(d => d.Name).Distinct().ToList();
            if (subCategories.Any())
            {
                var lstSubCategoryItem = unitOfWork.PotentialSubCategoryRepository.GetQuery(d => subCategories.Contains(d.Name))
                    .Select(d => new
                    {
                        d.Name,
                        d.ColorCode,
                    })
                    .ToList();
                foreach (var item in result.Items)
                {
                    item.Color = lstSubCategoryItem.Where(x => x.Name == item.Name).Select(d => d.ColorCode).FirstOrDefault();
                }
            }

            #region Fake Data
            //var items = new List<PotentialIncidentPieChartModel>
            //{
            //    new PotentialIncidentPieChartModel
            //    {
            //        Name = "Process LOPC",
            //        Value = 60,
            //        Color = "#9AD8D2"
            //    },
            //    new PotentialIncidentPieChartModel
            //    {
            //        Name = "Non-process LOPC",
            //        Value = 10,
            //        Color = "#FDB924"
            //    },
            //    new PotentialIncidentPieChartModel
            //    {
            //        Name = "Others",
            //        Value = 40,
            //        Color = "#315D95"
            //    },
            //};

            //var result = new PotentialIncidentPieChartViewModel
            //{
            //    Items = items
            //};
            #endregion

            return result;
        }
    }
}
