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
//    public class GetNearRepeatTabHandler : BaseInsightDashboardHandler, ICommandHandler<GetNearRepeatTabCommand, List<NearRepeatTabViewModel>>
//    {
//        public GetNearRepeatTabHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
//            base(unitOfWork, signInManager)
//        {
//        }

//        public async Task<List<NearRepeatTabViewModel>> ExecuteAsync(GetNearRepeatTabCommand request)
//        {
//            await this.UpdateHierachyToRequestAsync(request);

//            var query = unitOfWork.UAUCReportChecklistRepository.GetQuery()
//                .Select(d => new UAUCInsightDto()
//                {
//                    ReportId = d.UAUCReportId,
//                    Status = d.UAUCReport.Status,
//                    ObservationDateTime = d.UAUCReport.ObservationDateTime,
//                    Rid = d.UAUCReport.Analytic.Rid,
//                    Duplicate = d.UAUCReport.Analytic.Duplicate,
//                    LocationName = d.UAUCReport.Location.Name,
//                    Observation = d.UAUCReport.Observation,

//                    ParentChecklistId = d.ParentChecklistId,
//                    IsHideForUAUC = d.UAUCReport.Location.IsHideForUAUC,
//                    LocationId = d.UAUCReport.LocationId,
//                    OpuId = d.UAUCReport.MDEnterpriseId,
//                    BuId = d.UAUCReport.BuId,
//                });

//            query = query.Where(d => d.Rid > 0);
//            if (request.ParentChecklistId != null)
//                query = query.Where(d => d.ParentChecklistId == request.ParentChecklistId);

//            switch (request.TabName)
//            {
//                case Constant.UAUCInsight.TabName.CORPORATION:
//                case Constant.UAUCInsight.TabName.BU:
//                    query = query.Where(d => d.Duplicate == (byte)Model.Enums.UAUCNearRepeatType.NearRepeat);
//                    break;
//                case Constant.UAUCInsight.TabName.OPU:
//                    break;
//                default:
//                    break;
//            }
//            query = this.ApplyFilter(query, request, false);

//            var result = new List<NearRepeatTabViewModel>();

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

//                        var tabModel = new NearRepeatTabViewModel()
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

//                        var tabModel = new NearRepeatTabViewModel()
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
//            //var result = new List<NearRepeatTabViewModel>()
//            //{
//            //    new NearRepeatTabViewModel() { Organization = "Upstream", Total = 200 },
//            //    new NearRepeatTabViewModel() { Organization = "Downstream", Total = 200 },
//            //    new NearRepeatTabViewModel() { Organization = "PD&T", Total = 200 },
//            //    new NearRepeatTabViewModel() { Organization = "Others", Total = 200 },
//            //    new NearRepeatTabViewModel() { Organization = "MISC", Total = 200 },
//            //    new NearRepeatTabViewModel() { Organization = "Other Desc", Total = 200 },
//            //};
//            #endregion

//            return result;
//        }
//    }
//}

