using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class SearchUAUCByLevelHandler : BaseInsightDashboardHandler, ICommandHandler<SearchUAUCByLevelCommand, PaginatedResult<UAUCByLevelItemViewModel>>
    {
        public SearchUAUCByLevelHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PaginatedResult<UAUCByLevelItemViewModel>> ExecuteAsync(SearchUAUCByLevelCommand request)
        {
            var pageIndex = request.PageNumber;
            var pageSize = request.PageSize;

            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery(t => !t.IsSafeAct)
                .Select(d => new UAUCInsightSearchDto()
                {
                    Id = d.Id,
                    ReportNo = d.ReportNo,
                    ObservationDateTime = d.ObservationDateTime,
                    Site = d.Location.Name,
                    Observation = d.Observation,
                    TypeOfSubmission = d.TypeOfSubmission,
                    ObserverInsertedBy = new ObserverViewModel()
                    {
                        UserId = d.InsertedById,
                        Name = d.InsertedBy.DisplayName,
                        HasImage = d.InsertedBy.ThumbnailPhoto != null,
                    },
                    ObserverReporterId = d.ReporterId != null ?
                        new ObserverViewModel()
                        {
                            UserId = d.ReporterId.Value,
                            Name = d.ReporterUser.DisplayName,
                            HasImage = d.ReporterUser.ThumbnailPhoto != null,
                        } : null,
                    ObserverReporter = new ObserverViewModel()
                    {
                        UserId = Guid.Empty,
                        Name = d.Reporter,
                        HasImage = false,
                    },
                    CorrectionImmediateAction = d.CorrectionImmediateAction,
                    Endorser = d.EndorserUser.DisplayName,
                    ParentChecklistNames = d.ParentChecklistNames,
                    SubmittedActionItems = d.ActionItems.Where(a => a.Status != Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Draft
                                                        && a.Status != Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionVerified
                                                        && a.Status != Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionCancelled),
                    HasActionItem = d.ActionItems.Any(),

                    // Addition Fields
                    Status = d.Status,
                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsSafeAct = d.IsSafeAct,
                    AiscObservationSource = d.AiscObservationSource,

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

            query = this.ApplySearchFilter(query, request);

            #region filter by Tab Name

            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                case Constant.UAUCInsight.TabName.BU:
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    if (request.SubBuId != null)
                        query = query.Where(d => d.OpuId == request.ChildLocationId
                                            || (d.OpuId.HasValue && request.ChildLocationLeafIds.Contains(d.OpuId.Value)));
                    else
                        query = query.Where(d => d.LocationId == request.ChildLocationId || request.ChildLocationLeafIds.Contains(d.LocationId.Value));
                    break;
            }

            #endregion

            #region filter by Child Tab

            var fromOverdueDate = DateTime.Today;
            var toOverdueDate = DateTime.Today.AddDays(request.OverdueDateRange).AddDays(1).AddSeconds(-1);
            var fromDate = DateTime.Today.AddDays(-request.DateRange);
            var toDate = DateTime.Today.AddDays(1).AddSeconds(-1);
            switch (request.ReportCategory)
            {
                case Constant.UAUCInsight.ChildTabCode.Overdue:
                    query = query.Where(d => d.SubmittedActionItems.Any(a => a.DueDate < fromOverdueDate));
                    break;
                case Constant.UAUCInsight.ChildTabCode.OverdueLowerOrEqualDay:
                    query = query.Where(d => d.SubmittedActionItems.Any(a => fromOverdueDate <= a.DueDate && a.DueDate <= toOverdueDate));
                    break;
                case Constant.UAUCInsight.ChildTabCode.OverdueGreatDay:
                    query = query.Where(d => d.SubmittedActionItems.Any(a => a.DueDate > toOverdueDate));
                    break;
                case Constant.UAUCInsight.ChildTabCode.ClosedWithActionItem:
                    query = query.Where(d => d.Status == Constant.UAUC.UAUCReportStatus.Closed && d.HasActionItem);
                    break;
                case Constant.UAUCInsight.ChildTabCode.ClosedWithoutActionItem:
                    query = query.Where(d => d.Status == Constant.UAUC.UAUCReportStatus.Closed && !d.HasActionItem);
                    break;
                default:
                    break;
            }

            #endregion

            IQueryable<UAUCByLevelItemViewModel> q = null;
            switch (request.ReportCategory)
            {
                case Constant.UAUCInsight.ChildTabCode.ClosedWithActionItem:
                    q = query.Select(d => new UAUCByLevelItemViewModel
                    {
                        Id = d.Id,
                        ReferenceNo = d.ReportNo,
                        Date = d.ObservationDateTime,
                        Site = d.Site,
                        ParentChecklistNames = d.ParentChecklistNames,
                        Observation = d.Observation,
                        TypeOfSubmission = d.TypeOfSubmission,
                        ObserverInsertedBy = d.ObserverInsertedBy,
                        ObserverReporterId = d.ObserverReporterId,
                        ObserverReporter = d.ObserverReporter,
                        Action = d.CorrectionImmediateAction,
                        Endorser = d.Endorser
                    });
                    break;
                default:
                    q = query.Select(d => new UAUCByLevelItemViewModel
                    {
                        Id = d.Id,
                        ReferenceNo = d.ReportNo,
                        Date = d.ObservationDateTime,
                        Site = d.Site,
                        ParentChecklistNames = d.ParentChecklistNames,
                        Observation = d.Observation,
                        TypeOfSubmission = d.TypeOfSubmission,
                        ObserverInsertedBy = d.ObserverInsertedBy,
                        ObserverReporterId = d.ObserverReporterId,
                        ObserverReporter = d.ObserverReporter,
                        Action = d.CorrectionImmediateAction,
                    });
                    break;
            }

            #region Order

            if (!string.IsNullOrEmpty(request.OrderBy))
            {
                q = q.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }
            else
            {
                q = q.OrderByDescending(o => o.Date);
            }

            #endregion

            var totalCount = q.Count();
            var listItems = q.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new PaginatedResult<UAUCByLevelItemViewModel>(pageIndex, pageSize, totalCount, listItems);
        }
    }
}
