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
    public class GetIssuesInSafeObservationTabHandler : BaseInsightDashboardHandler, ICommandHandler<GetIssuesInSafeObservationTabCommand, List<IssuesInSafeObservationTabViewModel>>
    {
        public GetIssuesInSafeObservationTabHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<List<IssuesInSafeObservationTabViewModel>> ExecuteAsync(GetIssuesInSafeObservationTabCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);
            var query = unitOfWork.UAUCReportRepository.GetQuery(x => x.AnalyticSafe != null)
                .Select(d => new UAUCInsightDto()
                {
                    ObservationDateTime = d.ObservationDateTime,
                    Status = d.Status,
                    AnalyticSafe = d.AnalyticSafe,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    AiscObservationSource = d.AiscObservationSource,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                });

            query = this.ApplyFilter(query, request);
            if (request.IssueName != null)
            {
                query = query.Where(d => d.AnalyticSafe.Act1 == request.IssueName
                                        || d.AnalyticSafe.Act2 == request.IssueName
                                        || d.AnalyticSafe.Act3 == request.IssueName
                                        || d.AnalyticSafe.Act4 == request.IssueName
                                        || d.AnalyticSafe.Act5 == request.IssueName
                                        || d.AnalyticSafe.Act6 == request.IssueName
                                        || d.AnalyticSafe.Act7 == request.IssueName
                                        || d.AnalyticSafe.Act8 == request.IssueName
                                        || d.AnalyticSafe.Act9 == request.IssueName
                                        || d.AnalyticSafe.Act10 == request.IssueName);
            }

            var result = new List<IssuesInSafeObservationTabViewModel>();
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
                        var data = new IssuesInSafeObservationTabViewModel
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
                        var data = new IssuesInSafeObservationTabViewModel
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
                                Total = grp.Count()
                            }).ToList();
                        foreach (var child in request.ChildOrgs)
                        {
                            var data = new IssuesInSafeObservationTabViewModel
                            {
                                ChildLocationId = child.Id,
                                ChildLocationLeafIds = child.LeafOpuIds,
                                Organization = child.Name,
                                Count = grpOpuDataItems.Where(d => d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)).Sum(x => x.Total),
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
                                Total = grp.Count()
                            }).ToList();

                        if (request.ChildLocations.Any())
                        {
                            foreach (var childLocation in request.ChildLocations)
                            {
                                var data = new IssuesInSafeObservationTabViewModel
                                {
                                    ChildLocationId = childLocation.Id,
                                    ChildLocationLeafIds = childLocation.LeafLocationIds,
                                    Organization = childLocation.Name,
                                    Count = grpLocationDataItems.Where(d => d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)).Sum(x => x.Total),
                                };
                                result.Add(data);
                            }
                        }
                        else if (request.CurrentLocation != null)
                        {
                            var data = new IssuesInSafeObservationTabViewModel
                            {
                                ChildLocationId = request.LocationId,
                                Organization = request.CurrentLocation.Name,
                                Count = grpLocationDataItems.Where(d => d.LocationId == request.LocationId).Sum(x => x.Total),
                            };
                            result.Add(data);
                        }
                    }
                    break;
            }

            result = result.Where(x => x.Count > 0).ToList();

            #region Fake Data
            //var result = new List<IssuesInSafeObservationTabViewModel>()
            //{
            //    new IssuesInSafeObservationTabViewModel() { BuId= Guid.Parse("6edc500c-ab8b-409a-a2d0-7a2ab5e57f6d"), Organization = "Upstream", Count = 200 },
            //    new IssuesInSafeObservationTabViewModel() { BuId= Guid.Parse("dd2df481-a611-408a-8ddc-108c61856acc"), Organization = "Downstream", Count = 180 },
            //    new IssuesInSafeObservationTabViewModel() { BuId= Guid.Parse("3b9a2f90-e02d-4855-a594-fd88d84fe114"), Organization = "Property", Count = 20 },
            //    new IssuesInSafeObservationTabViewModel() { BuId= Guid.Parse("0216044b-be28-413d-ad74-1785f1636ea0"), Organization = "PD&T", Count = 120 },
            //    new IssuesInSafeObservationTabViewModel() { BuId= Guid.Parse("f90460a7-3075-48b0-94d9-83f672ca2b60"), Organization = "Others", Count = 168 },
            //    new IssuesInSafeObservationTabViewModel() { BuId= Guid.Parse("1da1cdce-dd0f-4237-bb7f-aadf39bd65d0"), Organization = "MISC", Count = 108 },
            //};
            #endregion

            return result;
        }
    }
}

