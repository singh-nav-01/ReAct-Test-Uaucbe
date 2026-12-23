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
    public class GetPotentialIncidentByLevelColumnChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetPotentialIncidentByLevelColumnChartCommand, PotentialIncidentByLevelColumnChartViewModel>
    {
        public GetPotentialIncidentByLevelColumnChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<PotentialIncidentByLevelColumnChartViewModel> ExecuteAsync(GetPotentialIncidentByLevelColumnChartCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    AiscObservationSource = d.AiscObservationSource,
                    IsNearMiss = d.IsNearMiss,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                });

            query = query.Where(d => d.IsNearMiss == false);
            query = query.Where(d => d.IllnessInjury == true || d.FireExplosion == true || d.Lopc == true);
            query = this.ApplyFilter(query, request);

            var result = new PotentialIncidentByLevelColumnChartViewModel();
            var illnessChartModel = new PotentialIncidentByLevelColumnChartModel()
            {
                Name = Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury,
                Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.IllnessInjury
            };
            var fireExChartModel = new PotentialIncidentByLevelColumnChartModel()
            {
                Name = Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion,
                Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.FireExplosion
            };
            var lopcChartModel = new PotentialIncidentByLevelColumnChartModel()
            {
                Name = Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort,
                Color = Constant.UAUCInsight.PotentialIncidentCategoryColor.LossOfPrimaryContainment
            };
            result.Items.Add(illnessChartModel);
            result.Items.Add(fireExChartModel);
            result.Items.Add(lopcChartModel);

            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                    // Get all Bussines Unit
                    var buItems = unitOfWork.MDEnterpriseRepository.GetQuery(d => d.EnterpriseType.Name == Constant.EnterpriseType.BusinessUnit)
                        .Select(d => new
                        {
                            d.Id,
                            d.Name
                        })
                        .OrderBy(d => d.Name)
                        .ToList();

                    query = query.Where(d => d.BuId != null);
                    var grpBUDataItems = query.GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc, d.BuId })
                        .Select(grp => new
                        {
                            grp.Key.IllnessInjury,
                            grp.Key.FireExplosion,
                            grp.Key.Lopc,
                            grp.Key.BuId,
                            Total = grp.Count(),
                        })
                        .ToList();

                    foreach (var buItem in buItems)
                    {
                        int countIllness = grpBUDataItems.Where(d => d.IllnessInjury == true && d.BuId == buItem.Id).Sum(d => d.Total);
                        int countFireEx = grpBUDataItems.Where(d => d.FireExplosion == true && d.BuId == buItem.Id).Sum(d => d.Total);
                        int countLopc = grpBUDataItems.Where(d => d.Lopc == true && d.BuId == buItem.Id).Sum(d => d.Total);
                        if (countIllness > 0 || countFireEx > 0 || countLopc > 0)
                        {
                            result.Labels.Add(buItem.Name);
                            illnessChartModel.Data.Add(countIllness);
                            fireExChartModel.Data.Add(countFireEx);
                            lopcChartModel.Data.Add(countLopc);
                        }
                    }
                    break;
                case Constant.UAUCInsight.TabName.BU:
                    if (request.BuId == null) return result;

                    // Get all OPU
                    var opuItems = unitOfWork.MDEnterpriseRepository.GetQuery(d => d.EnterpriseType.Name == Constant.EnterpriseType.OPU &&
                        (d.EnterpriseParent.EnterpriseParentId == request.BuId || d.EnterpriseParent.EnterpriseParent.EnterpriseParentId == request.BuId))
                        .Select(d => new
                        {
                            d.Id,
                            d.Name
                        })
                        .OrderBy(d => d.Name)
                        .ToList();

                    query = query.Where(d => d.OpuId != null);
                    var grpOPUDataItems = query.GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc, d.OpuId })
                        .Select(grp => new
                        {
                            grp.Key.IllnessInjury,
                            grp.Key.FireExplosion,
                            grp.Key.Lopc,
                            grp.Key.OpuId,
                            Total = grp.Count(),
                        })
                        .ToList();

                    foreach (var opuItem in opuItems)
                    {
                        int countIllness = grpOPUDataItems.Where(d => d.IllnessInjury == true && d.OpuId == opuItem.Id).Sum(d => d.Total);
                        int countFireEx = grpOPUDataItems.Where(d => d.FireExplosion == true && d.OpuId == opuItem.Id).Sum(d => d.Total);
                        int countLopc = grpOPUDataItems.Where(d => d.Lopc == true && d.OpuId == opuItem.Id).Sum(d => d.Total);
                        if (countIllness > 0 || countFireEx > 0 || countLopc > 0)
                        {
                            result.Labels.Add(opuItem.Name);
                            illnessChartModel.Data.Add(countIllness);
                            fireExChartModel.Data.Add(countFireEx);
                            lopcChartModel.Data.Add(countLopc);
                        }
                    }
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    if (request.ChildOrgs.Any())
                    {
                        var grpOpuDataItems = query.GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc, OpuId = d.OpuId })
                            .Select(grp => new
                            {
                                IllnessInjury = grp.Key.IllnessInjury,
                                FireExplosion = grp.Key.FireExplosion,
                                Lopc = grp.Key.Lopc,
                                OpuId = grp.Key.OpuId,
                                Total = grp.Count(),
                            })
                            .ToList();
                        foreach (var child in request.ChildOrgs)
                        {
                            int countIllness = grpOpuDataItems.Where(d => d.IllnessInjury == true && (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId))).Sum(d => d.Total);
                            int countFireEx = grpOpuDataItems.Where(d => d.FireExplosion == true && (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId))).Sum(d => d.Total);
                            int countLopc = grpOpuDataItems.Where(d => d.Lopc == true && (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId))).Sum(d => d.Total);
                            if (countIllness > 0 || countFireEx > 0 || countLopc > 0)
                            {
                                result.Labels.Add(child.Name);
                                illnessChartModel.Data.Add(countIllness);
                                fireExChartModel.Data.Add(countFireEx);
                                lopcChartModel.Data.Add(countLopc);
                            }
                        }
                    }
                    else if (request.ChildLocations.Any() || request.CurrentLocation != null)
                    {
                        // Group filter by Location
                        query = query.Where(d => d.LocationId != null);
                        var grpLocationDataItems = query.GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc, LocationId = d.LocationId.Value })
                            .Select(grp => new
                            {
                                IllnessInjury = grp.Key.IllnessInjury,
                                FireExplosion = grp.Key.FireExplosion,
                                Lopc = grp.Key.Lopc,
                                LocationId = grp.Key.LocationId,
                                Total = grp.Count(),
                            })
                            .ToList();

                        if (request.ChildLocations.Any())
                        {
                            foreach (var childLocation in request.ChildLocations)
                            {
                                int countIllness = grpLocationDataItems.Where(d => d.IllnessInjury == true && (d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId))).Sum(d => d.Total);
                                int countFireEx = grpLocationDataItems.Where(d => d.FireExplosion == true && (d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId))).Sum(d => d.Total);
                                int countLopc = grpLocationDataItems.Where(d => d.Lopc == true && (d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId))).Sum(d => d.Total);
                                if (countIllness > 0 || countFireEx > 0 || countLopc > 0)
                                {
                                    result.Labels.Add(childLocation.Name);
                                    illnessChartModel.Data.Add(countIllness);
                                    fireExChartModel.Data.Add(countFireEx);
                                    lopcChartModel.Data.Add(countLopc);
                                }
                            }
                        }
                        else if (request.CurrentLocation != null)
                        {
                            int countIllness = grpLocationDataItems.Where(d => d.IllnessInjury == true && d.LocationId == request.LocationId).Sum(d => d.Total);
                            int countFireEx = grpLocationDataItems.Where(d => d.FireExplosion == true && d.LocationId == request.LocationId).Sum(d => d.Total);
                            int countLopc = grpLocationDataItems.Where(d => d.Lopc == true && d.LocationId == request.LocationId).Sum(d => d.Total);
                            if (countIllness > 0 || countFireEx > 0 || countLopc > 0)
                            {
                                result.Labels.Add(request.CurrentLocation.Name);
                                illnessChartModel.Data.Add(countIllness);
                                fireExChartModel.Data.Add(countFireEx);
                                lopcChartModel.Data.Add(countLopc);
                            }
                        }
                    }
                    break;
                default:
                    break;
            }
            #region Fake Data
            //var result = new PotentialIncidentByLevelColumnChartViewModel()
            //{
            //    Labels = new List<string>() { "UPSTREAM", "DOWNSTREAM", "PROPERTY", "PD&T", "OTHERS", "MISC" },
            //    Items = new List<PotentialIncidentByLevelColumnChartModel>()
            //    {
            //        new PotentialIncidentByLevelColumnChartModel() { Name = "Illness/Injury", Data = new List<double>() { 49.9, 71.5, 106.4, 129.2, 144.0, 176.0 }, Color = "#ffbe4f" },
            //        new PotentialIncidentByLevelColumnChartModel() { Name = "Fire/Explosion", Data = new List<double>() { 83.6, 78.8, 98.5, 93.4, 106.0, 84.5 }, Color = "#04a09c" },
            //        new PotentialIncidentByLevelColumnChartModel() { Name = "LOPC", Data = new List<double>() { 48.9, 38.8, 39.3, 41.4, 47.0, 48.3 }, Color = "#cfcade" },
            //    }
            //};
            #endregion

            return result;
        }
    }
}
