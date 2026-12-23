using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetPotentialIncidentTabByLevelHandler : BaseInsightDashboardHandler, ICommandHandler<GetPotentialIncidentByLevelTabCommand, List<PotentialIncidentByLevelTabViewModel>>
    {
        public GetPotentialIncidentTabByLevelHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<List<PotentialIncidentByLevelTabViewModel>> ExecuteAsync(GetPotentialIncidentByLevelTabCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto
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

            query = this.ApplyFilter(query, request);

            var result = new List<PotentialIncidentByLevelTabViewModel>();

            #region Filter by Tab

            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                    var buItems = unitOfWork.MDEnterpriseRepository.GetQuery(x => x.EnterpriseType.Name == Constant.EnterpriseType.BusinessUnit)
                        .Select(d => new
                        {
                            d.Id,
                            d.Name
                        }).OrderBy(o => o.Name).ToList();

                    query = query.Where(x => x.BuId != null);
                    var grpItems = query.GroupBy(d => d.BuId)
                        .Select(grp => new
                        {
                            BuId = grp.Key,
                            Total = grp.Count()
                        }).ToList();

                    foreach (var item in buItems)
                    {
                        var data = new PotentialIncidentByLevelTabViewModel
                        {
                            BuId = item.Id,
                            Organization = item.Name,
                            Count = grpItems.Where(grp => grp.BuId == item.Id).Sum(x => x.Total)
                        };

                        result.Add(data);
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
                        }).OrderBy(o => o.Name).ToList();

                    query = query.Where(d => d.OpuId != null);
                    var grpOPUItems = query.GroupBy(d => d.OpuId)
                       .Select(grp => new
                       {
                           OpuId = grp.Key,
                           Total = grp.Count()
                       }).ToList();

                    foreach (var item in opuItems)
                    {
                        var data = new PotentialIncidentByLevelTabViewModel
                        {
                            OpuId = item.Id,
                            Organization = item.Name,
                            Count = grpOPUItems.Where(grp => grp.OpuId == item.Id).Sum(x => x.Total)
                        };

                        result.Add(data);
                    }
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    if (request.ChildOrgs.Any())
                    {
                        var grpOpuDataItems = query.GroupBy(d => d.OpuId)
                            .Select(grp => new
                            {
                                OpuId = grp.Key,
                                Total = grp.Count(),
                            })
                            .ToList();
                        foreach (var child in request.ChildOrgs)
                        {
                            var data = new PotentialIncidentByLevelTabViewModel
                            {
                                ChildLocationId = child.Id,
                                ChildLocationLeafIds = child.LeafOpuIds,
                                Organization = child.Name,
                                Count = grpOpuDataItems.Where(d => d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)).Sum(x => x.Total)
                            };
                            result.Add(data);
                        }
                    }
                    else if (request.ChildLocations.Any() || request.CurrentLocation != null)
                    {
                        // Group filter by Location
                        query = query.Where(d => d.LocationId != null);
                        var grpLocationDataItems = query.GroupBy(d => d.LocationId.Value)
                            .Select(grp => new
                            {
                                LocationId = grp.Key,
                                Total = grp.Count(),
                            })
                            .ToList();

                        if (request.ChildLocations.Any())
                        {
                            foreach (var childLocation in request.ChildLocations)
                            {
                                var data = new PotentialIncidentByLevelTabViewModel
                                {
                                    ChildLocationId = childLocation.Id,
                                    ChildLocationLeafIds = childLocation.LeafLocationIds,
                                    Organization = childLocation.Name,
                                    Count = grpLocationDataItems.Where(d => d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)).Sum(x => x.Total)
                                };
                                result.Add(data);
                            }
                        }
                        else if (request.CurrentLocation != null)
                        {
                            var data = new PotentialIncidentByLevelTabViewModel
                            {
                                ChildLocationId = request.LocationId,
                                Organization = request.CurrentLocation.Name,
                                Count = grpLocationDataItems.Where(d => d.LocationId == request.LocationId).Sum(x => x.Total)
                            };
                            result.Add(data);
                        }
                    }
                    break;
            }

            #endregion

            result = result.Where(x => x.Count > 0).ToList();

            #region fake data

            //var result = new List<PotentialIncidentByLevelTabViewModel>()
            //{
            //    new PotentialIncidentByLevelTabViewModel() { Organization = "Upstream", Total = 200 },
            //    new PotentialIncidentByLevelTabViewModel() { Organization = "Downstream", Total = 200 },
            //    new PotentialIncidentByLevelTabViewModel() { Organization = "PD&T", Total = 200 },
            //    new PotentialIncidentByLevelTabViewModel() { Organization = "Others", Total = 200 },
            //    new PotentialIncidentByLevelTabViewModel() { Organization = "MISC", Total = 200 },
            //    new PotentialIncidentByLevelTabViewModel() { Organization = "Other Desc", Total = 200 },
            //};

            #endregion

            return result;
        }
    }
}

