//using Petronas.Core.Command;
//using Petronas.Core.Common;
//using Petronas.Data.Infrastructure;
//using Petronas.Data.Managers;
//using Petronas.Domain.Commands;
//using Petronas.Domain.Models;
//using Petronas.Domain.ViewModel;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Petronas.Domain.Handlers
//{
//    public class GetNearRepeatDuplicateTabHandler : BaseInsightDashboardHandler, ICommandHandler<GetNearRepeatDuplicateTabCommand, List<NearRepeatDuplicateTabViewModel>>
//    {
//        public GetNearRepeatDuplicateTabHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
//            base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<List<NearRepeatDuplicateTabViewModel>> ExecuteAsync(GetNearRepeatDuplicateTabCommand request)
//        {
//            await this.UpdateHierachyToRequestAsync(request);

//            var query = unitOfWork.UAUCReportChecklistRepository.GetQuery()
//                .Select(d => new UAUCInsightDto()
//                {
//                    ReportId = d.UAUCReportId,
//                    Status = d.UAUCReport.Status,
//                    ObservationDateTime = d.UAUCReport.ObservationDateTime,
//                    Rid = d.UAUCReport.Analytic.Rid,
//                    LocationName = d.UAUCReport.Location.Name,
//                    Observation = d.UAUCReport.Observation,
//                    Duplicate = d.UAUCReport.Analytic.Duplicate,

//                    ParentChecklistId = d.ParentChecklistId,
//                    IsHideForUAUC = d.UAUCReport.Location.IsHideForUAUC,
//                    LocationId = d.UAUCReport.LocationId,
//                    OpuId = d.UAUCReport.MDEnterpriseId,
//                    BuId = d.UAUCReport.BuId,
//                });

//            query = query.Where(d => d.Rid > 0);
//            query = query.Where(d => d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.Duplicate);
//            if (request.ParentChecklistId != null)
//                query = query.Where(d => d.ParentChecklistId == request.ParentChecklistId);

//            query = this.ApplyFilter(query, request, false);

//            var result = new List<NearRepeatDuplicateTabViewModel>();

//            #region Filter by Tab

//            switch (request.TabName)
//            {
//                case Constant.UAUCInsight.TabName.CORPORATION:
//                    var buItems = unitOfWork.MDEnterpriseRepository.GetQuery(x => x.EnterpriseType.Name == Constant.EnterpriseType.BusinessUnit)
//                        .Select(d => new
//                        {
//                            d.Id,
//                            d.Name
//                        }).OrderBy(o => o.Name).ToList();

//                    query = query.Where(x => x.BuId != null);
//                    var grpItems = query.GroupBy(d => new { d.BuId, d.Observation, d.LocationId, d.LocationName })
//                        .Select(grp => new
//                        {
//                            grp.Key.BuId,
//                            grp.Key.Observation,
//                            grp.Key.LocationId,
//                            grp.Key.LocationName,
//                            Total = grp.Select(d => d.ReportId).Distinct().Count()
//                        }).ToList();

//                    foreach (var buItem in buItems)
//                    {
//                        var itemsByBU = grpItems.Where(grp => grp.Total > 0 && grp.BuId == buItem.Id).ToList();

//                        var tabModel = new NearRepeatDuplicateTabViewModel()
//                        {
//                            BuId = buItem.Id,
//                            Organization = buItem.Name,
//                            Count = itemsByBU.Sum(x => x.Total)
//                        };

//                        tabModel.ObservationLocations = itemsByBU.GroupBy(d => new { d.LocationId, d.LocationName, d.Observation })
//                            .Select(grp => new ObservationLocationModel()
//                            {
//                                BuId = buItem.Id,
//                                LocationId = grp.Key.LocationId,
//                                LocationName = grp.Key.LocationName,
//                                Observation = grp.Key.Observation,
//                                Count = grp.Sum(d => d.Total)
//                            })
//                            .OrderByDescending(d => d.Count)
//                            .Take(20)
//                            .ToList();

//                        result.Add(tabModel);
//                    }
//                    break;

//                case Constant.UAUCInsight.TabName.BU:
//                    if (request.BuId == null) return result;

//                    // Get all OPU
//                    var opuItems = unitOfWork.MDEnterpriseRepository.GetQuery(d => d.EnterpriseType.Name == Constant.EnterpriseType.OPU &&
//                        (d.EnterpriseParent.EnterpriseParentId == request.BuId || d.EnterpriseParent.EnterpriseParent.EnterpriseParentId == request.BuId))
//                        .Select(d => new
//                        {
//                            d.Id,
//                            d.Name
//                        }).OrderBy(o => o.Name).ToList();

//                    query = query.Where(d => d.OpuId != null);
//                    var grpOPUItems = query.GroupBy(d => new { d.OpuId, d.Observation, d.LocationId, d.LocationName })
//                       .Select(grp => new
//                       {
//                           grp.Key.OpuId,
//                           grp.Key.Observation,
//                           grp.Key.LocationId,
//                           grp.Key.LocationName,
//                           Total = grp.Select(d => d.ReportId).Distinct().Count()
//                       }).ToList();

//                    foreach (var opuItem in opuItems)
//                    {
//                        var itemsByOPU = grpOPUItems.Where(grp => grp.Total > 0 && grp.OpuId == opuItem.Id).ToList();

//                        var tabModel = new NearRepeatDuplicateTabViewModel()
//                        {
//                            OpuId = opuItem.Id,
//                            Organization = opuItem.Name,
//                            Count = itemsByOPU.Sum(x => x.Total)
//                        };

//                        tabModel.ObservationLocations = itemsByOPU.GroupBy(d => new { d.LocationId, d.LocationName, d.Observation })
//                            .Select(grp => new ObservationLocationModel()
//                            {
//                                OpuId = opuItem.Id,
//                                LocationId = grp.Key.LocationId,
//                                LocationName = grp.Key.LocationName,
//                                Observation = grp.Key.Observation,
//                                Count = grp.Sum(d => d.Total)
//                            })
//                            .OrderByDescending(d => d.Count)
//                            .Take(20)
//                            .ToList();

//                        result.Add(tabModel);
//                    }
//                    break;
//            }

//            #endregion

//            result = result.Where(x => x.Count > 0).ToList();

//            #region Fake Data
//            //var tempBuId = Guid.NewGuid();
//            //var result = new List<NearRepeatDuplicateTabViewModel>()
//            //{
//            //    new NearRepeatDuplicateTabViewModel() {
//            //        BuId = tempBuId,
//            //        Organization = "Upstream",
//            //        Count = 24,
//            //        ObservationLocations = new List<ObservationLocationModel>()
//            //        {
//            //            new ObservationLocationModel()
//            //            {
//            //                BuId = tempBuId,
//            //                Observation = "Scatteerd/left Object",
//            //                LocationId = Guid.NewGuid(),
//            //                LocationName = "ANGSI",
//            //                Count = 1
//            //            },
//            //            new ObservationLocationModel()
//            //            {
//            //                BuId = tempBuId,
//            //                Observation = "Water Pondong",
//            //                LocationId = Guid.NewGuid(),
//            //                LocationName = "BEKOK",
//            //                Count = 5
//            //            },
//            //            new ObservationLocationModel()
//            //            {
//            //                BuId = tempBuId,
//            //                Observation = "Crroded Support",
//            //                LocationId = Guid.NewGuid(),
//            //                LocationName = "DUYONG",
//            //                Count = 1
//            //            },
//            //            new ObservationLocationModel()
//            //            {
//            //                BuId = tempBuId,
//            //                Observation = "Loosse Swafsing",
//            //                LocationId = Guid.NewGuid(),
//            //                LocationName = "TANGGA BOUCT",
//            //                Count = 1
//            //            },
//            //            new ObservationLocationModel()
//            //            {
//            //                BuId = tempBuId,
//            //                Observation = "Impova Starage of PPE",
//            //                LocationId = Guid.NewGuid(),
//            //                LocationName = "SEPAT",
//            //                Count = 1
//            //            },
//            //            new ObservationLocationModel()
//            //            {
//            //                BuId = tempBuId,
//            //                Observation = "Corroded Srating",
//            //                LocationId = Guid.NewGuid(),
//            //                LocationName = "TIONG",
//            //                Count = 1
//            //            },
//            //        },
//            //    },
//            //    new NearRepeatDuplicateTabViewModel() { Organization = "Downstream", Count = 14 },
//            //    new NearRepeatDuplicateTabViewModel() { Organization = "PD&T", Count = 5 },
//            //    new NearRepeatDuplicateTabViewModel() { Organization = "Others", Count = 23 },
//            //    new NearRepeatDuplicateTabViewModel() { Organization = "MISC", Count = 12 },
//            //    new NearRepeatDuplicateTabViewModel() { Organization = "Property", Count = 10 },
//            //};
//            #endregion

//            return result;
//        }
//    }
//}

