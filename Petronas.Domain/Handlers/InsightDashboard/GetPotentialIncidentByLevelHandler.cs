using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Extensions;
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
    public class GetPotentialIncidentByLevelHandler : BaseInsightDashboardHandler, ICommandHandler<GetPotentialIncidentByLevelCommand, List<List<PotentialIncidentByLevelViewModel>>>
    {
        public GetPotentialIncidentByLevelHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<List<List<PotentialIncidentByLevelViewModel>>> ExecuteAsync(GetPotentialIncidentByLevelCommand request)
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

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    AiscObservationSource = d.AiscObservationSource,
                    IsNearMiss = d.IsNearMiss,
                });

            query = query.Where(x => x.IsNearMiss == false);

            query = query.Where(d => d.IllnessInjury == true || d.FireExplosion == true || d.Lopc == true);
            query = this.ApplyFilter(query, request);


            var result = new List<List<PotentialIncidentByLevelViewModel>>();
            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                    // Get all Bussines Unit
                    var buItems = unitOfWork.MDEnterpriseRepository.GetQuery(d => d.EnterpriseType.Name == Constant.EnterpriseType.BusinessUnit)
                        .Select(d => new
                        {
                            Id = d.Id,
                            Name = d.Name
                        })
                        .OrderBy(d => d.Name)
                        .ToList();

                    query = query.Where(d => d.BuId != null);
                    var grpBUDataItems = query.GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc, d.BuId })
                        .Select(grp => new
                        {
                            IllnessInjury = grp.Key.IllnessInjury,
                            FireExplosion = grp.Key.FireExplosion,
                            Lopc = grp.Key.Lopc,
                            BuId = grp.Key.BuId,
                            Total = grp.Count(),
                        })
                        .ToList();

                    var lstBuValue = new List<PotentialIncidentByLevelViewModel>();
                    foreach (var buItem in buItems)
                    {
                        var uaucModel = new PotentialIncidentByLevelViewModel()
                        {
                            Name = buItem.Name,
                            InjuryValue = grpBUDataItems.Where(d => d.IllnessInjury == true && d.BuId == buItem.Id).Sum(d => d.Total),
                            FireValue = grpBUDataItems.Where(d => d.FireExplosion == true && d.BuId == buItem.Id).Sum(d => d.Total),
                            LopcValue = grpBUDataItems.Where(d => d.Lopc == true && d.BuId == buItem.Id).Sum(d => d.Total),
                        };

                        uaucModel.Total = uaucModel.InjuryValue + uaucModel.FireValue + uaucModel.LopcValue;

                        lstBuValue.Add(uaucModel);
                    }
                    lstBuValue = lstBuValue.Where(d => d.Total > 0).OrderByDescending(d => d.Total).ThenBy(d => d.Name).ToList();
                    result = lstBuValue.SplitList(request.PageSize);

                    break;
                case Constant.UAUCInsight.TabName.BU:
                    if (request.BuId == null) return result;

                    // Get all OPU
                    var opuItems = unitOfWork.MDEnterpriseRepository.GetQuery(d => d.EnterpriseType.Name == Constant.EnterpriseType.OPU &&
                        (d.EnterpriseParent.EnterpriseParentId == request.BuId || d.EnterpriseParent.EnterpriseParent.EnterpriseParentId == request.BuId))
                        .Select(d => new
                        {
                            Id = d.Id,
                            Name = d.Name
                        })
                        .OrderBy(d => d.Name)
                        .ToList();

                    query = query.Where(d => d.OpuId != null);
                    var grpOPUDataItems = query.GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc, d.OpuId })
                        .Select(grp => new
                        {
                            IllnessInjury = grp.Key.IllnessInjury,
                            FireExplosion = grp.Key.FireExplosion,
                            Lopc = grp.Key.Lopc,
                            OpuId = grp.Key.OpuId,
                            Total = grp.Count(),
                        })
                        .ToList();

                    var lstOpuValue = new List<PotentialIncidentByLevelViewModel>();
                    foreach (var opuItem in opuItems)
                    {
                        var uaucModel = new PotentialIncidentByLevelViewModel()
                        {
                            Name = opuItem.Name,
                            InjuryValue = grpOPUDataItems.Where(d => d.IllnessInjury == true && d.OpuId == opuItem.Id).Sum(d => d.Total),
                            FireValue = grpOPUDataItems.Where(d => d.FireExplosion == true && d.OpuId == opuItem.Id).Sum(d => d.Total),
                            LopcValue = grpOPUDataItems.Where(d => d.Lopc == true && d.OpuId == opuItem.Id).Sum(d => d.Total),
                        };

                        uaucModel.Total = uaucModel.InjuryValue + uaucModel.FireValue + uaucModel.LopcValue;

                        lstOpuValue.Add(uaucModel);
                    }
                    lstOpuValue = lstOpuValue.Where(d => d.Total > 0).OrderByDescending(d => d.Total).ThenBy(d => d.Name).ToList();
                    result = lstOpuValue.SplitList(request.PageSize);
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    var lstLocationValue = new List<PotentialIncidentByLevelViewModel>();
                    if (request.ChildOrgs.Any())
                    {
                        // Group filter by Opu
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
                            var uaucModel = new PotentialIncidentByLevelViewModel()
                            {
                                Name = child.Name,
                                InjuryValue = grpOpuDataItems.Where(d => d.IllnessInjury == true && (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId))).Sum(d => d.Total),
                                FireValue = grpOpuDataItems.Where(d => d.FireExplosion == true && (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId))).Sum(d => d.Total),
                                LopcValue = grpOpuDataItems.Where(d => d.Lopc == true && (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId))).Sum(d => d.Total),
                            };

                            uaucModel.Total = uaucModel.InjuryValue + uaucModel.FireValue + uaucModel.LopcValue;

                            lstLocationValue.Add(uaucModel);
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
                                var uaucModel = new PotentialIncidentByLevelViewModel()
                                {
                                    Name = childLocation.Name,
                                    InjuryValue = grpLocationDataItems.Where(d => d.IllnessInjury == true && (d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId))).Sum(d => d.Total),
                                    FireValue = grpLocationDataItems.Where(d => d.FireExplosion == true && (d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId))).Sum(d => d.Total),
                                    LopcValue = grpLocationDataItems.Where(d => d.Lopc == true && (d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId))).Sum(d => d.Total),
                                };

                                uaucModel.Total = uaucModel.InjuryValue + uaucModel.FireValue + uaucModel.LopcValue;

                                lstLocationValue.Add(uaucModel);
                            }
                        }
                        else if (request.CurrentLocation != null) // Location Leaf
                        {
                            var uaucModel = new PotentialIncidentByLevelViewModel()
                            {
                                Name = request.CurrentLocation.Name,
                                InjuryValue = grpLocationDataItems.Where(d => d.IllnessInjury == true && d.LocationId == request.LocationId).Sum(d => d.Total),
                                FireValue = grpLocationDataItems.Where(d => d.FireExplosion == true && d.LocationId == request.LocationId).Sum(d => d.Total),
                                LopcValue = grpLocationDataItems.Where(d => d.Lopc == true && d.LocationId == request.LocationId).Sum(d => d.Total),
                            };

                            uaucModel.Total = uaucModel.InjuryValue + uaucModel.FireValue + uaucModel.LopcValue;

                            lstLocationValue.Add(uaucModel);
                        }
                    }

                    lstLocationValue = lstLocationValue.Where(d => d.Total > 0).OrderByDescending(d => d.Total).ThenBy(d => d.Name).ToList();
                    result = lstLocationValue.SplitList(request.PageSize);
                    break;
                default:
                    break;
            }

            //#region Fake Data
            //var result = new ProbableIncidentsByBUViewModel[][] {
            //    new ProbableIncidentsByBUViewModel[]
            //    {
            //        new ProbableIncidentsByBUViewModel { Name= "Downstream", Total= 20, InjuryValue= 15, FireValue= 3, LopcValue= 2 },
            //        new ProbableIncidentsByBUViewModel { Name= "Upstream", Total= 18, InjuryValue= 10, FireValue= 9, LopcValue= 0 },
            //        new ProbableIncidentsByBUViewModel { Name= "Others", Total= 2, InjuryValue= 1, FireValue= 1, LopcValue= 20 },
            //        new ProbableIncidentsByBUViewModel { Name= "Gas & New Energy", Total= 6, InjuryValue= 3, FireValue= 1, LopcValue= 2 },
            //    },
            //    new ProbableIncidentsByBUViewModel[]
            //    {
            //        new ProbableIncidentsByBUViewModel { Name= "Downstream 2", Total= 20, InjuryValue= 15, FireValue= 3, LopcValue= 2 },
            //        new ProbableIncidentsByBUViewModel { Name= "Upstream 2", Total= 18, InjuryValue= 10, FireValue= 9, LopcValue= 0 },
            //        new ProbableIncidentsByBUViewModel { Name= "Others 2", Total= 2, InjuryValue= 1, FireValue= 1, LopcValue= 20 },
            //        new ProbableIncidentsByBUViewModel { Name= "Gas & New Energy 2", Total= 6, InjuryValue= 3, FireValue= 1, LopcValue= 2 },
            //    }
            //};
            //#endregion

            return result;
        }
    }
}