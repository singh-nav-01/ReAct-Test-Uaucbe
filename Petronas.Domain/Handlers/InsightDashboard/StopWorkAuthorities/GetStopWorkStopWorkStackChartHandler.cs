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
    public class GetStopWorkStopWorkStackChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetStopWorkStopWorkStackChartCommand, StopWorkStackChartViewModel>
    {
        public GetStopWorkStopWorkStackChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<StopWorkStackChartViewModel> ExecuteAsync(GetStopWorkStopWorkStackChartCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsSafeAct = d.IsSafeAct,

                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    StopWork = d.StopWork,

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
            query = query.Where(x => x.StopWork == true);

            query = this.ApplyFilter(query, request);

            var result = new StopWorkStackChartViewModel();
            var unsafeActChartModel = new StopWorkStackChartModel
            {
                Name = Constant.UAUC.HazardClassification.UnsafeActShort,
                Color = Constant.UAUCInsight.HazardClassificationColor.UnsafeAct
            };

            var unsafeConditionChartModel = new StopWorkStackChartModel
            {
                Name = Constant.UAUC.HazardClassification.UnsafeConditionShort,
                Color = Constant.UAUCInsight.HazardClassificationColor.UnsafeCondition
            };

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
                    var grpBUDataItems = query.GroupBy(d => new { d.IsUnsafeAct, d.IsUnsafeCondition, d.BuId })
                        .Select(grp => new
                        {
                            grp.Key.IsUnsafeAct,
                            grp.Key.IsUnsafeCondition,
                            grp.Key.BuId,
                            Total = grp.Count(),
                        })
                        .ToList();

                    foreach (var buItem in buItems)
                    {
                        int countUnsafeAct = grpBUDataItems.Where(d => d.IsUnsafeAct && d.BuId == buItem.Id).Sum(d => d.Total);
                        int countUnsafeCondition = grpBUDataItems.Where(d => d.IsUnsafeCondition && d.BuId == buItem.Id).Sum(d => d.Total);

                        if (countUnsafeAct > 0 || countUnsafeCondition > 0)
                        {
                            result.Labels.Add(buItem.Name);
                            unsafeActChartModel.Data.Add(countUnsafeAct);
                            unsafeConditionChartModel.Data.Add(countUnsafeCondition);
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
                    var grpOPUDataItems = query.GroupBy(d => new { d.IsUnsafeAct, d.IsUnsafeCondition, d.OpuId })
                        .Select(grp => new
                        {
                            grp.Key.IsUnsafeAct,
                            grp.Key.IsUnsafeCondition,
                            grp.Key.OpuId,
                            Total = grp.Count(),
                        })
                        .ToList();

                    foreach (var opuItem in opuItems)
                    {
                        int countUnsafeAct = grpOPUDataItems.Where(d => d.IsUnsafeAct && d.OpuId == opuItem.Id).Sum(d => d.Total);
                        int countUnsafeCondition = grpOPUDataItems.Where(d => d.IsUnsafeCondition && d.OpuId == opuItem.Id).Sum(d => d.Total);

                        if (countUnsafeAct > 0 || countUnsafeCondition > 0)
                        {
                            result.Labels.Add(opuItem.Name);
                            unsafeActChartModel.Data.Add(countUnsafeAct);
                            unsafeConditionChartModel.Data.Add(countUnsafeCondition);
                        }
                    }
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    if (request.ChildOrgs.Any())
                    {
                        var grpOpuDataItems = query.GroupBy(d => new { d.IsUnsafeAct, d.IsUnsafeCondition, OpuId = d.OpuId })
                            .Select(grp => new
                            {
                                IsUnsafeAct = grp.Key.IsUnsafeAct,
                                IsUnsafeCondition = grp.Key.IsUnsafeCondition,
                                OpuId = grp.Key.OpuId,
                                Total = grp.Count(),
                            })
                            .ToList();
                        foreach (var child in request.ChildOrgs)
                        {
                            int countUnsafeAct = grpOpuDataItems.Where(d => d.IsUnsafeAct && (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId))).Sum(d => d.Total);
                            int countUnsafeCondition = grpOpuDataItems.Where(d => d.IsUnsafeCondition && (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId))).Sum(d => d.Total);
                            if (countUnsafeAct > 0 || countUnsafeCondition > 0)
                            {
                                result.Labels.Add(child.Name);
                                unsafeActChartModel.Data.Add(countUnsafeAct);
                                unsafeConditionChartModel.Data.Add(countUnsafeCondition);
                            }
                        }
                    }
                    else if (request.ChildLocations.Any() || request.CurrentLocation != null)
                    {
                        // Group filter by Location
                        query = query.Where(d => d.LocationId != null);
                        var grpLocationDataItems = query.GroupBy(d => new { d.IsUnsafeAct, d.IsUnsafeCondition, LocationId = d.LocationId.Value })
                            .Select(grp => new
                            {
                                IsUnsafeAct = grp.Key.IsUnsafeAct,
                                IsUnsafeCondition = grp.Key.IsUnsafeCondition,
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
                                if (countUnsafeAct > 0 || countUnsafeCondition > 0)
                                {
                                    result.Labels.Add(childLocation.Name);
                                    unsafeActChartModel.Data.Add(countUnsafeAct);
                                    unsafeConditionChartModel.Data.Add(countUnsafeCondition);
                                }
                            }
                        }
                        else if (request.CurrentLocation != null)
                        {
                            int countUnsafeAct = grpLocationDataItems.Where(d => d.IsUnsafeAct && d.LocationId == request.LocationId).Sum(d => d.Total);
                            int countUnsafeCondition = grpLocationDataItems.Where(d => d.IsUnsafeCondition && d.LocationId == request.LocationId).Sum(d => d.Total);
                            if (countUnsafeAct > 0 || countUnsafeCondition > 0)
                            {
                                result.Labels.Add(request.CurrentLocation.Name);
                                unsafeActChartModel.Data.Add(countUnsafeAct);
                                unsafeConditionChartModel.Data.Add(countUnsafeCondition);
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            result.Items.Add(unsafeActChartModel);
            result.Items.Add(unsafeConditionChartModel);

            return result;
        }
    }
}
