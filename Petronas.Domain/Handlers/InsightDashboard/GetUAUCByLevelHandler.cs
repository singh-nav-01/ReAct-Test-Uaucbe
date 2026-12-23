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
    public class GetUAUCByLevelHandler : BaseInsightDashboardHandler, ICommandHandler<GetUAUCByLevelCommand, UAUCByLevelViewModel>
    {
        public GetUAUCByLevelHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<UAUCByLevelViewModel> ExecuteAsync(GetUAUCByLevelCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,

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

            query = this.ApplyFilter(query, request);

            var result = new UAUCByLevelViewModel();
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
                        .ToList();

                    query = query.Where(d => d.BuId != null);
                    var grpBUDataItems = query.GroupBy(d => new { d.BuId })
                        .Select(grp => new
                        {
                            BuId = grp.Key.BuId,
                            Total = grp.Count(),
                        })
                        .ToList();

                    var lstBUValue = new List<UAUCByLevelModel>();
                    foreach (var buItem in buItems)
                    {
                        var uaucModel = new UAUCByLevelModel()
                        {
                            Name = buItem.Name,
                            Value = grpBUDataItems.Where(d => d.BuId == buItem.Id).Sum(d => d.Total)
                        };
                        lstBUValue.Add(uaucModel);
                    }
                    lstBUValue = lstBUValue.Where(d => d.Value > 0).OrderByDescending(d => d.Value).ThenBy(d => d.Name).ToList();
                    result.Items = lstBUValue.SplitList(request.PageSize);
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
                        .ToList();

                    query = query.Where(d => d.OpuId != null);
                    var grpOPUDataItems = query.GroupBy(d => d.OpuId)
                        .Select(grp => new
                        {
                            OpuId = grp.Key,
                            Total = grp.Count(),
                        })
                        .ToList();

                    var lstOpuValue = new List<UAUCByLevelModel>();
                    foreach (var opuItem in opuItems)
                    {
                        var uaucModel = new UAUCByLevelModel()
                        {
                            Name = opuItem.Name,
                            Value = grpOPUDataItems.Where(d => d.OpuId == opuItem.Id).Sum(d => d.Total)
                        };
                        lstOpuValue.Add(uaucModel);
                    }
                    lstOpuValue = lstOpuValue.Where(d => d.Value > 0).OrderByDescending(d => d.Value).ThenBy(d => d.Name).ToList();
                    result.Items = lstOpuValue.SplitList(request.PageSize);
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    var lstLocationValue = new List<UAUCByLevelModel>();
                    if (request.ChildOrgs.Any())
                    {
                        // Group filter by Opu
                        var grpOpuDataItems = query.GroupBy(d => d.OpuId)
                            .Select(grp => new
                            {
                                OpuId = grp.Key,
                                Total = grp.Count(),
                            })
                            .ToList();

                        foreach (var child in request.ChildOrgs)
                        {
                            var uaucModel = new UAUCByLevelModel()
                            {
                                Name = child.Name,
                                Value = grpOpuDataItems.Where(d => d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)).Sum(d => d.Total)
                            };
                            lstLocationValue.Add(uaucModel);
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
                                var uaucModel = new UAUCByLevelModel()
                                {
                                    Name = childLocation.Name,
                                    Value = grpLocationDataItems.Where(d => d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)).Sum(d => d.Total)
                                };
                                lstLocationValue.Add(uaucModel);
                            }
                        }
                        else if (request.CurrentLocation != null) // Location Leaf
                        {
                            var uaucModel = new UAUCByLevelModel()
                            {
                                Name = request.CurrentLocation.Name,
                                Value = grpLocationDataItems.Where(d => d.LocationId == request.LocationId).Sum(d => d.Total)
                            };
                            lstLocationValue.Add(uaucModel);
                        }
                    }

                    lstLocationValue = lstLocationValue.Where(d => d.Value > 0).OrderByDescending(d => d.Value).ThenBy(d => d.Name).ToList();
                    result.Items = lstLocationValue.SplitList(request.PageSize);
                    break;
                default:
                    break;
            }

            #region Fake Data
            //var result = new UAUCByBUViewModel()
            //{
            //    MaxValue = 38,
            //    items = new UAUCByBUModel[][]
            //        {
            //        new UAUCByBUModel[]
            //        {
            //            new UAUCByBUModel() { Name = "Downstream", Value= 20 },
            //            new UAUCByBUModel() { Name = "Upstream", Value= 17 },
            //            new UAUCByBUModel() { Name = "Others", Value= 15 },
            //            new UAUCByBUModel() { Name = "Gas & New Energy", Value= 15 },
            //        },
            //        new UAUCByBUModel[]
            //        {
            //            new UAUCByBUModel() { Name = "Downstream 2", Value= 24 },
            //            new UAUCByBUModel() { Name = "Upstream 2", Value= 38 },
            //            new UAUCByBUModel() { Name = "Others 2", Value= 14 },
            //            new UAUCByBUModel() { Name = "Gas & New Energy 2", Value= 17 },
            //        },
            //        }
            //};
            #endregion

            return result;
        }
    }
}