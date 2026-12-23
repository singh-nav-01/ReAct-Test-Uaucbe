using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetUAUCByLevelTabHandler : BaseInsightDashboardHandler, ICommandHandler<GetUAUCByLevelTabCommand, List<UAUCByLevelTabViewModel>>
    {
        public GetUAUCByLevelTabHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<List<UAUCByLevelTabViewModel>> ExecuteAsync(GetUAUCByLevelTabCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery(t => !t.IsSafeAct)
                .Select(d => new UAUCInsightDto
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,
                    CountActionItems = d.ActionItems.Count(t => t.Status != null && t.Status != ""),
                    DueDates = d.ActionItems.Where(a => a.Status != null && a.Status != "" && a.Status != Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Draft
                                                        && a.Status != Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionVerified
                                                        && a.Status != Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionCancelled).OrderByDescending(a => a.DueDate).Select(a => a.DueDate).ToList(),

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

            switch (request.HazardClassification)
            {
                case Constant.UAUC.HazardClassification.UnsafeAct:
                    query = query.Where(d => d.IsUnsafeAct);
                    break;
                case Constant.UAUC.HazardClassification.UnsafeCondition:
                    query = query.Where(d => d.IsUnsafeCondition);
                    break;
                case Constant.UAUC.HazardClassification.SafeAct:
                    query = query.Where(d => d.IsSafeAct);
                    break;
                default:
                    break;
            }

            query = query.Where(d => d.IsNearMiss == false);
            query = this.ApplyFilter(query, request);

            var result = new List<UAUCByLevelTabViewModel>();

            #region Filter by Tab

            var fromOverdueDate = DateTime.Today;
            var toOverdueDate = DateTime.Today.AddDays(request.OverdueDateRange).AddDays(1).AddSeconds(-1);
            var fromDate = DateTime.Today.AddDays(-request.DateRange);
            var toDate = DateTime.Today.AddDays(1).AddSeconds(-1);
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
                    var grpItems = query.GroupBy(d => new { d.BuId, d.Status })
                        .Select(grp => new
                        {
                            grp.Key.BuId,
                            grp.Key.Status,
                            Total = grp.Count(),
                            Items = grp.Where(d => d.CountActionItems > 0).Select(d => new // Optimize query
                            {
                                d.CountActionItems,
                                d.DueDates,
                            })
                        }).ToList();

                    foreach (var item in buItems)
                    {
                        var data = new UAUCByLevelTabViewModel
                        {
                            BuId = item.Id,
                            Organization = item.Name,
                            //Count = grpItems.Where(d => d.BuId == item.Id).Sum(x => x.Total),

                            Overdue = grpItems.Where(d => d.BuId == item.Id).SelectMany(d => d.Items).Count(i => i.DueDates.Any(dt => dt < fromOverdueDate)),
                            OverdueActionItem = grpItems.Where(d => d.BuId == item.Id).SelectMany(d => d.Items).SelectMany(t => t.DueDates).Count(i => i < fromOverdueDate),
                            OverdueOpenLessDays = grpItems.Where(d => d.BuId == item.Id).SelectMany(d => d.Items).Count(i => i.DueDates.Any(dt => fromOverdueDate <= dt && dt <= toOverdueDate)),
                            OverdueOpenLessDaysActionItem = grpItems.Where(d => d.BuId == item.Id).SelectMany(d => d.Items).SelectMany(t => t.DueDates).Count(i => fromOverdueDate <= i && i <= toOverdueDate),

                            OverdueOpenHigherDays = grpItems.Where(d => d.BuId == item.Id).SelectMany(d => d.Items).Count(i => i.DueDates.Any(dt => dt > toOverdueDate)),
                            OverdueOpenHigherDaysActionItem = grpItems.Where(d => d.BuId == item.Id).SelectMany(d => d.Items).SelectMany(t => t.DueDates).Count(i => i > toOverdueDate),

                            ClosedWithActionItem = grpItems.Where(d => d.BuId == item.Id && d.Status == Constant.UAUC.UAUCReportStatus.Closed).SelectMany(d => d.Items).Count(i => i.CountActionItems > 0),
                            ClosedActionItem = grpItems.Where(d => d.BuId == item.Id && d.Status == Constant.UAUC.UAUCReportStatus.Closed).SelectMany(d => d.Items).Sum(i => i.CountActionItems),

                            Closed = grpItems.Where(d => d.BuId == item.Id && d.Status == Constant.UAUC.UAUCReportStatus.Closed).Sum(d => d.Total),
                        };

                        data.Count = data.Overdue + data.OverdueActionItem + data.OverdueOpenLessDays
                                        + data.OverdueOpenLessDaysActionItem + data.OverdueOpenHigherDays
                                        + data.OverdueOpenHigherDaysActionItem + data.ClosedActionItem
                                        + data.ClosedWithActionItem + data.Closed;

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
                    var grpOPUItems = query.GroupBy(d => new { d.Status, d.OpuId })
                       .Select(grp => new
                       {
                           grp.Key.OpuId,
                           grp.Key.Status,
                           Total = grp.Count(),
                           Items = grp.Where(d => d.CountActionItems > 0).Select(d => new // Optimize query
                           {
                               d.CountActionItems,
                               d.DueDates,
                           })
                       }).ToList();

                    foreach (var item in opuItems)
                    {
                        var data = new UAUCByLevelTabViewModel
                        {
                            OpuId = item.Id,
                            Organization = item.Name,
                            //Count = grpOPUItems.Where(d => d.OpuId == item.Id).Sum(x => x.Total),

                            Overdue = grpOPUItems.Where(d => d.OpuId == item.Id).SelectMany(d => d.Items).Count(i => i.DueDates.Any(dt => dt < fromOverdueDate)),
                            OverdueActionItem = grpOPUItems.Where(d => d.OpuId == item.Id).SelectMany(d => d.Items).SelectMany(t => t.DueDates).Count(i => i < fromOverdueDate),

                            OverdueOpenLessDays = grpOPUItems.Where(d => d.OpuId == item.Id).SelectMany(d => d.Items).Count(i => i.DueDates.Any(dt => fromOverdueDate <= dt && dt <= toOverdueDate)),
                            OverdueOpenLessDaysActionItem = grpOPUItems.Where(d => d.OpuId == item.Id).SelectMany(d => d.Items).SelectMany(t => t.DueDates).Count(i => fromOverdueDate <= i && i <= toOverdueDate),

                            OverdueOpenHigherDays = grpOPUItems.Where(d => d.OpuId == item.Id).SelectMany(d => d.Items).Count(i => i.DueDates.Any(dt => dt > toOverdueDate)),
                            OverdueOpenHigherDaysActionItem = grpOPUItems.Where(d => d.OpuId == item.Id).SelectMany(d => d.Items).SelectMany(t => t.DueDates).Count(i => i > toOverdueDate),

                            ClosedWithActionItem = grpOPUItems.Where(d => d.OpuId == item.Id && d.Status == Constant.UAUC.UAUCReportStatus.Closed).SelectMany(d => d.Items).Count(i => i.CountActionItems > 0),
                            ClosedActionItem = grpOPUItems.Where(d => d.OpuId == item.Id && d.Status == Constant.UAUC.UAUCReportStatus.Closed).SelectMany(d => d.Items).Sum(i => i.CountActionItems),

                            Closed = grpOPUItems.Where(d => d.OpuId == item.Id && d.Status == Constant.UAUC.UAUCReportStatus.Closed).Sum(d => d.Total),
                        };

                        data.Count = data.Overdue + data.OverdueActionItem + data.OverdueOpenLessDays
                                        + data.OverdueOpenLessDaysActionItem + data.OverdueOpenHigherDays
                                        + data.OverdueOpenHigherDaysActionItem + data.ClosedActionItem
                                        + data.ClosedWithActionItem + data.Closed;

                        result.Add(data);
                    }
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    if (request.ChildOrgs.Any())
                    {
                        var grpOpuDataItems = query.GroupBy(d => new { d.Status, OpuId = d.OpuId })
                            .Select(grp => new
                            {
                                grp.Key.OpuId,
                                grp.Key.Status,
                                Total = grp.Count(),
                                Items = grp.Where(d => d.CountActionItems > 0).Select(d => new // Optimize query
                                {
                                    d.CountActionItems,
                                    d.DueDates,
                                })
                            })
                            .ToList();
                        foreach (var child in request.ChildOrgs)
                        {
                            var data = new UAUCByLevelTabViewModel
                            {
                                ChildLocationId = child.Id,
                                ChildLocationLeafIds = child.LeafOpuIds,
                                Organization = child.Name,
                                //Count = grpOpuDataItems.Where(d => d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)).Sum(x => x.Total),

                                Overdue = grpOpuDataItems.Where(d => d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)).SelectMany(d => d.Items).Count(i => i.DueDates.Any(dt => dt < fromOverdueDate)),
                                OverdueActionItem = grpOpuDataItems.Where(d => d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)).SelectMany(d => d.Items).SelectMany(t => t.DueDates).Count(i => i < fromOverdueDate),

                                OverdueOpenLessDays = grpOpuDataItems.Where(d => d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)).SelectMany(d => d.Items).Count(i => i.DueDates.Any(dt => fromOverdueDate <= dt && dt <= toOverdueDate)),
                                OverdueOpenLessDaysActionItem = grpOpuDataItems.Where(d => d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)).SelectMany(d => d.Items).SelectMany(t => t.DueDates).Count(i => fromOverdueDate <= i && i <= toOverdueDate),

                                OverdueOpenHigherDays = grpOpuDataItems.Where(d => d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)).SelectMany(d => d.Items).Count(i => i.DueDates.Any(dt => dt > toOverdueDate)),
                                OverdueOpenHigherDaysActionItem = grpOpuDataItems.Where(d => d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)).SelectMany(d => d.Items).SelectMany(t => t.DueDates).Count(i => i > toOverdueDate),

                                ClosedWithActionItem = grpOpuDataItems.Where(d => (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)) && d.Status == Constant.UAUC.UAUCReportStatus.Closed).SelectMany(d => d.Items).Count(i => i.CountActionItems > 0),
                                ClosedActionItem = grpOpuDataItems.Where(d => (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)) && d.Status == Constant.UAUC.UAUCReportStatus.Closed).SelectMany(d => d.Items).Sum(i => i.CountActionItems),

                                Closed = grpOpuDataItems.Where(d => (d.OpuId == child.Id || child.LeafOpuIds.Contains(d.OpuId)) && d.Status == Constant.UAUC.UAUCReportStatus.Closed).Sum(d => d.Total),
                            };

                            data.Count = data.Overdue + data.OverdueActionItem + data.OverdueOpenLessDays
                                        + data.OverdueOpenLessDaysActionItem + data.OverdueOpenHigherDays
                                        + data.OverdueOpenHigherDaysActionItem + data.ClosedActionItem
                                        + data.ClosedWithActionItem + data.Closed;

                            result.Add(data);
                        }
                    }
                    else if (request.ChildLocations.Any() || request.CurrentLocation != null)
                    {
                        // Group filter by Location
                        query = query.Where(d => d.LocationId != null);
                        var grpLocationDataItems = query.GroupBy(d => new { d.Status, LocationId = d.LocationId.Value })
                            .Select(grp => new
                            {
                                grp.Key.LocationId,
                                grp.Key.Status,
                                Total = grp.Count(),
                                Items = grp.Where(d => d.CountActionItems > 0).Select(d => new // Optimize query
                                {
                                    d.CountActionItems,
                                    d.DueDates,
                                })
                            })
                            .ToList();

                        if (request.ChildLocations.Any())
                        {
                            foreach (var childLocation in request.ChildLocations)
                            {
                                var data = new UAUCByLevelTabViewModel
                                {
                                    ChildLocationId = childLocation.Id,
                                    ChildLocationLeafIds = childLocation.LeafLocationIds,
                                    Organization = childLocation.Name,
                                    //Count = grpLocationDataItems.Where(d => d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)).Sum(x => x.Total),

                                    Overdue = grpLocationDataItems.Where(d => d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)).SelectMany(d => d.Items).Count(i => i.DueDates.Any(dt => dt < fromOverdueDate)),
                                    OverdueActionItem = grpLocationDataItems.Where(d => d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)).SelectMany(d => d.Items).SelectMany(t => t.DueDates).Count(i => i < fromOverdueDate),

                                    OverdueOpenLessDays = grpLocationDataItems.Where(d => d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)).SelectMany(d => d.Items).Count(i => i.DueDates.Any(dt => fromOverdueDate <= dt && dt <= toOverdueDate)),
                                    OverdueOpenLessDaysActionItem = grpLocationDataItems.Where(d => d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)).SelectMany(d => d.Items).SelectMany(t => t.DueDates).Count(i => fromOverdueDate <= i && i <= toOverdueDate),

                                    OverdueOpenHigherDays = grpLocationDataItems.Where(d => d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)).SelectMany(d => d.Items).Count(i => i.DueDates.Any(dt => dt > toOverdueDate)),
                                    OverdueOpenHigherDaysActionItem = grpLocationDataItems.Where(d => d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)).SelectMany(d => d.Items).SelectMany(t => t.DueDates).Count(i => i > toOverdueDate),

                                    ClosedWithActionItem = grpLocationDataItems.Where(d => (d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)) && d.Status == Constant.UAUC.UAUCReportStatus.Closed).SelectMany(d => d.Items).Count(i => i.CountActionItems > 0),
                                    ClosedActionItem = grpLocationDataItems.Where(d => (d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)) && d.Status == Constant.UAUC.UAUCReportStatus.Closed).SelectMany(d => d.Items).Sum(i => i.CountActionItems),

                                    Closed = grpLocationDataItems.Where(d => (d.LocationId == childLocation.Id || childLocation.LeafLocationIds.Contains(d.LocationId)) && d.Status == Constant.UAUC.UAUCReportStatus.Closed).Sum(d => d.Total),
                                };

                                data.Count = data.Overdue + data.OverdueActionItem + data.OverdueOpenLessDays
                                        + data.OverdueOpenLessDaysActionItem + data.OverdueOpenHigherDays
                                        + data.OverdueOpenHigherDaysActionItem + data.ClosedActionItem
                                        + data.ClosedWithActionItem + data.Closed;

                                result.Add(data);
                            }
                        }
                        else if (request.CurrentLocation != null)
                        {
                            var data = new UAUCByLevelTabViewModel
                            {
                                ChildLocationId = request.LocationId,
                                Organization = request.CurrentLocation.Name,
                                //Count = grpLocationDataItems.Where(d => d.LocationId == request.LocationId).Sum(x => x.Total),

                                Overdue = grpLocationDataItems.Where(d => d.LocationId == request.LocationId).SelectMany(d => d.Items).Count(i => i.DueDates.Any(dt => dt > toOverdueDate)),
                                OverdueActionItem = grpLocationDataItems.Where(d => d.LocationId == request.LocationId).SelectMany(d => d.Items).Where(i => i.DueDates.Any(dt => dt > toOverdueDate)).Sum(a => a.CountActionItems),

                                OverdueOpenLessDays = grpLocationDataItems.Where(d => d.LocationId == request.LocationId).SelectMany(d => d.Items).Count(i => i.DueDates.Any(dt => dt > toOverdueDate)),
                                OverdueOpenLessDaysActionItem = grpLocationDataItems.Where(d => d.LocationId == request.LocationId).SelectMany(d => d.Items).Where(i => i.DueDates.Any(dt => dt > toOverdueDate)).Sum(a => a.CountActionItems),

                                OverdueOpenHigherDays = grpLocationDataItems.Where(d => d.LocationId == request.LocationId).SelectMany(d => d.Items).Count(i => i.DueDates.Any(dt => dt > toOverdueDate)),
                                OverdueOpenHigherDaysActionItem = grpLocationDataItems.Where(d => d.LocationId == request.LocationId).SelectMany(d => d.Items).Where(i => i.DueDates.Any(dt => dt > toOverdueDate)).Sum(a => a.CountActionItems),

                                ClosedWithActionItem = grpLocationDataItems.Where(d => d.LocationId == request.LocationId && d.Status == Constant.UAUC.UAUCReportStatus.Closed).SelectMany(d => d.Items).Count(i => i.CountActionItems > 0),
                                ClosedActionItem = grpLocationDataItems.Where(d => d.LocationId == request.LocationId && d.Status == Constant.UAUC.UAUCReportStatus.Closed).SelectMany(d => d.Items).Sum(i => i.CountActionItems),

                                Closed = grpLocationDataItems.Where(d => d.LocationId == request.LocationId && d.Status == Constant.UAUC.UAUCReportStatus.Closed).Sum(d => d.Total),
                            };

                            data.Count = data.Overdue + data.OverdueActionItem + data.OverdueOpenLessDays
                                        + data.OverdueOpenLessDaysActionItem + data.OverdueOpenHigherDays
                                        + data.OverdueOpenHigherDaysActionItem + data.ClosedActionItem
                                        + data.ClosedWithActionItem + data.Closed;

                            result.Add(data);
                        }
                    }
                    break;
            }

            #endregion

            result = result.Where(x => x.Count > 0).ToList();

            #region Fake Data

            //var result = new List<UAUCByLevelTabViewModel>()
            //{
            //    new UAUCByLevelTabViewModel() { Organization = "Upstream", Total = 200, OpenLess10days = 100, OpenHigher10days = 20, Close = 80 },
            //    new UAUCByLevelTabViewModel() { Organization = "Downstream", Total = 200, OpenLess10days = 100, OpenHigher10days = 20, Close = 80 },
            //    new UAUCByLevelTabViewModel() { Organization = "PD&T", Total = 200, OpenLess10days = 100, OpenHigher10days = 20, Close = 80 },
            //    new UAUCByLevelTabViewModel() { Organization = "Others", Total = 200, OpenLess10days = 100, OpenHigher10days = 20, Close = 80 },
            //    new UAUCByLevelTabViewModel() { Organization = "MISC", Total = 200, OpenLess10days = 100, OpenHigher10days = 20, Close = 80 },
            //    new UAUCByLevelTabViewModel() { Organization = "Other Desc", Total = 200, OpenLess10days = 100, OpenHigher10days = 20, Close = 80 },
            //};

            #endregion

            return result;
        }
    }
}
