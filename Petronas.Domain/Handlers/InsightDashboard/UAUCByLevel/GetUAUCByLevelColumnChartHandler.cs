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
    public class GetUAUCByLevelColumnChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetUAUCByLevelColumnChartCommand, UAUCByLevelColumnChartViewModel>
    {
        public GetUAUCByLevelColumnChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<UAUCByLevelColumnChartViewModel> ExecuteAsync(GetUAUCByLevelColumnChartCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsSafeAct = d.IsSafeAct,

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
            query = this.ApplyFilter(query, request);

            var result = new UAUCByLevelColumnChartViewModel();
            var unsafeActChartModel = new UAUCByLevelColumnChartModel()
            {
                Name = Constant.UAUC.HazardClassification.UnsafeAct,
                Color = Constant.UAUCInsight.HazardClassificationColor.UnsafeAct
            };
            var unsafeConditionChartModel = new UAUCByLevelColumnChartModel()
            {
                Name = Constant.UAUC.HazardClassification.UnsafeCondition,
                Color = Constant.UAUCInsight.HazardClassificationColor.UnsafeCondition
            };
            var safeActChartModel = new UAUCByLevelColumnChartModel()
            {
                Name = Constant.UAUC.HazardClassification.SafeAct,
                Color = Constant.UAUCInsight.HazardClassificationColor.SafeAct
            };
            result.Items.Add(unsafeActChartModel);
            result.Items.Add(unsafeConditionChartModel);
            result.Items.Add(safeActChartModel);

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
                    var grpBUDataItems = query.GroupBy(d => new { d.IsUnsafeAct, d.IsUnsafeCondition, d.IsSafeAct, d.BuId })
                        .Select(grp => new
                        {
                            grp.Key.IsUnsafeAct,
                            grp.Key.IsUnsafeCondition,
                            grp.Key.IsSafeAct,
                            grp.Key.BuId,
                            Total = grp.Count(),
                        })
                        .ToList();

                    foreach (var buItem in buItems)
                    {
                        int countUnsafeAct = grpBUDataItems.Where(d => d.IsUnsafeAct && d.BuId == buItem.Id).Sum(d => d.Total);
                        int countUnsafeCondition = grpBUDataItems.Where(d => d.IsUnsafeCondition && d.BuId == buItem.Id).Sum(d => d.Total);
                        int countSafeAct = grpBUDataItems.Where(d => d.IsSafeAct && d.BuId == buItem.Id).Sum(d => d.Total);
                        if (countUnsafeAct > 0 || countUnsafeCondition > 0 || countSafeAct > 0)
                        {
                            result.Labels.Add(buItem.Name);
                            unsafeActChartModel.Data.Add(countUnsafeAct);
                            unsafeConditionChartModel.Data.Add(countUnsafeCondition);
                            safeActChartModel.Data.Add(countSafeAct);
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
                    var grpOPUDataItems = query.GroupBy(d => new { d.IsUnsafeAct, d.IsUnsafeCondition, d.IsSafeAct, d.OpuId })
                        .Select(grp => new
                        {
                            grp.Key.IsUnsafeAct,
                            grp.Key.IsUnsafeCondition,
                            grp.Key.IsSafeAct,
                            grp.Key.OpuId,
                            Total = grp.Count(),
                        })
                        .ToList();

                    foreach (var opuItem in opuItems)
                    {
                        int countUnsafeAct = grpOPUDataItems.Where(d => d.IsUnsafeAct && d.OpuId == opuItem.Id).Sum(d => d.Total);
                        int countUnsafeCondition = grpOPUDataItems.Where(d => d.IsUnsafeCondition && d.OpuId == opuItem.Id).Sum(d => d.Total);
                        int countSafeAct = grpOPUDataItems.Where(d => d.IsSafeAct && d.OpuId == opuItem.Id).Sum(d => d.Total);
                        if (countUnsafeAct > 0 || countUnsafeCondition > 0 || countSafeAct > 0)
                        {
                            result.Labels.Add(opuItem.Name);
                            unsafeActChartModel.Data.Add(countUnsafeAct);
                            unsafeConditionChartModel.Data.Add(countUnsafeCondition);
                            safeActChartModel.Data.Add(countSafeAct);
                        }
                    }
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    if (request.ChildOrgs.Any())
                    {
                        var grpOpuDataItems = query.GroupBy(d => new { d.IsUnsafeAct, d.IsUnsafeCondition, d.IsSafeAct, OpuId = d.OpuId })
                            .Select(grp => new
                            {
                                IsUnsafeAct = grp.Key.IsUnsafeAct,
                                IsUnsafeCondition = grp.Key.IsUnsafeCondition,
                                IsSafeAct = grp.Key.IsSafeAct,
                                OpuId = grp.Key.OpuId,
                                Total = grp.Count(),
                            })
                            .ToList();
                        foreach (var child in request.ChildOrgs)
                        {
                            int countUnsafeAct = grpOpuDataItems.Where(d => d.IsUnsafeAct && (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId))).Sum(d => d.Total);
                            int countUnsafeCondition = grpOpuDataItems.Where(d => d.IsUnsafeCondition && (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId))).Sum(d => d.Total);
                            int countSafeAct = grpOpuDataItems.Where(d => d.IsSafeAct && (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId))).Sum(d => d.Total);
                            if (countUnsafeAct > 0 || countUnsafeCondition > 0 || countSafeAct > 0)
                            {
                                result.Labels.Add(child.Name);
                                unsafeActChartModel.Data.Add(countUnsafeAct);
                                unsafeConditionChartModel.Data.Add(countUnsafeCondition);
                                safeActChartModel.Data.Add(countSafeAct);
                            }
                        }
                    }
                    else if (request.ChildLocations.Any() || request.CurrentLocation != null)
                    {
                        // Group filter by Location
                        query = query.Where(d => d.LocationId != null);
                        var grpLocationDataItems = query.GroupBy(d => new { d.IsUnsafeAct, d.IsUnsafeCondition, d.IsSafeAct, LocationId = d.LocationId.Value })
                            .Select(grp => new
                            {
                                IsUnsafeAct = grp.Key.IsUnsafeAct,
                                IsUnsafeCondition = grp.Key.IsUnsafeCondition,
                                IsSafeAct = grp.Key.IsSafeAct,
                                LocationId = grp.Key.LocationId,
                                Total = grp.Count(),
                            })
                            .ToList();

                        if (request.ChildLocations.Any())
                        {
                            foreach (var childLocation in request.ChildLocations)
                            {
                                int countUnsafeAct = grpLocationDataItems.Where(d => d.IsUnsafeAct && (d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId))).Sum(d => d.Total);
                                int countUnsafeCondition = grpLocationDataItems.Where(d => d.IsUnsafeCondition && (d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId))).Sum(d => d.Total);
                                int countSafeAct = grpLocationDataItems.Where(d => d.IsSafeAct && (d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId))).Sum(d => d.Total);
                                if (countUnsafeAct > 0 || countUnsafeCondition > 0 || countSafeAct > 0)
                                {
                                    result.Labels.Add(childLocation.Name);
                                    unsafeActChartModel.Data.Add(countUnsafeAct);
                                    unsafeConditionChartModel.Data.Add(countUnsafeCondition);
                                    safeActChartModel.Data.Add(countSafeAct);
                                }
                            }
                        }
                        else if (request.CurrentLocation != null)
                        {
                            int countUnsafeAct = grpLocationDataItems.Where(d => d.IsUnsafeAct && d.LocationId == request.LocationId).Sum(d => d.Total);
                            int countUnsafeCondition = grpLocationDataItems.Where(d => d.IsUnsafeCondition && d.LocationId == request.LocationId).Sum(d => d.Total);
                            int countSafeAct = grpLocationDataItems.Where(d => d.IsSafeAct && d.LocationId == request.LocationId).Sum(d => d.Total);
                            if (countUnsafeAct > 0 || countUnsafeCondition > 0 || countSafeAct > 0)
                            {
                                result.Labels.Add(request.CurrentLocation.Name);
                                unsafeActChartModel.Data.Add(countUnsafeAct);
                                unsafeConditionChartModel.Data.Add(countUnsafeCondition);
                                safeActChartModel.Data.Add(countSafeAct);
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            #region Fake Data
            //var result = new UAUCByLevelColumnChartViewModel()
            //{
            //    Labels = new List<string>() { "UPSTREAM", "DOWNSTREAM", "PROPERTY", "PD&T", "OTHERS", "MISC" },
            //    Items = new List<UAUCByLevelColumnChartModel>()
            //    {
            //        new UAUCByLevelColumnChartModel() { Name = "Unsafe Act", Data = new List<double>() { 49.9, 71.5, 106.4, 129.2, 144.0, 176.0 }, Color = "#ffbe4f" },
            //        new UAUCByLevelColumnChartModel() { Name = "Unsafe Condition", Data = new List<double>() { 83.6, 78.8, 98.5, 93.4, 106.0, 84.5 }, Color = "#58478d" },
            //        new UAUCByLevelColumnChartModel() { Name = "Safe Act", Data = new List<double>() { 48.9, 38.8, 39.3, 41.4, 47.0, 48.3 }, Color = "#9ad8d2" },
            //    }
            //};
            #endregion

            return result;
        }
    }
}
