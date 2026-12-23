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
    public class SearchRejectedUnsafeConditionHandler : BaseInsightDashboardHandler, ICommandHandler<SearchRejectedUnsafeConditionCommand, PaginatedResult<RejectedUnsafeConditionItemViewModel>>
    {
        public SearchRejectedUnsafeConditionHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PaginatedResult<RejectedUnsafeConditionItemViewModel>> ExecuteAsync(SearchRejectedUnsafeConditionCommand request)
        {
            var pageIndex = request.PageNumber;
            var pageSize = request.PageSize;

            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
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
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    ParentChecklistNames = d.ParentChecklistNames,

                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,

                    RejectedBy = d.RejectedById != null ? new ObserverViewModel()
                    {
                        UserId = d.RejectedById.Value,
                        Name = d.RejectedBy.DisplayName,
                        HasImage = d.RejectedBy.ThumbnailPhoto != null,
                    } : null,
                    RejectedDate = d.RejectedDate,
                    ReasonForRejection = d.ReasonForRejection,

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
                    IsNearMiss = d.IsNearMiss,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                });

            query = query.Where(d => d.IsNearMiss == false);

            #region Filter
            query = query.Where(d => d.IsHideForUAUC != true);
            query = query.Where(d => !d.IsWFH);
            // filter by status Pending Endorsement
            query = query.Where(x => x.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Rejected);
            query = query.Where(x => x.IsUnsafeCondition == true);
            if (request.StartDate != null)
            {
                var fromDate = request.StartDate.Value.Date;
                query = query.Where(d => d.ObservationDateTime >= fromDate);
            }
            if (request.EndDate != null)
            {
                var toDate = request.EndDate.Value.Date.AddDays(1).AddSeconds(-1);
                query = query.Where(d => d.ObservationDateTime <= toDate);
            }
            switch (request.ReporterType)
            {
                case Constant.UAUCInsight.ReporterType.Staff:
                    query = query.Where(d => d.IsStaff);
                    break;
                case Constant.UAUCInsight.ReporterType.Contractor:
                    query = query.Where(d => !d.IsStaff);
                    break;
            }

            if (request.BuId != null)
            {
                query = query.Where(d => d.BuId == request.BuId || d.BuPdtId == request.BuId);
            }
            if (request.OpuLeafIds.Any())
            {
                query = query.Where(d => (d.OpuId.HasValue && request.OpuLeafIds.Contains(d.OpuId.Value))
                                    || request.OpuLeafIds.Contains(d.OpuPdtId.Value));
            }
            if (request.OpuId != null)
            {
                query = query.Where(d => d.OpuId == request.OpuId || d.OpuPdtId == request.OpuId);
            }
            if (request.LocationId != null)
            {
                if (request.LocationLeafIds.Any())
                {
                    var locationLeafIds = request.LocationLeafIds;
                    if (request.LocationId != null)
                        locationLeafIds.Add(request.LocationId.Value);
                    query = query.Where(d => locationLeafIds.Contains(d.LocationId.Value) || locationLeafIds.Contains(d.LocationPdtId.Value));
                }
                else
                    query = query.Where(d => d.LocationId == request.LocationId || d.LocationPdtId == request.LocationId);
            }

            #endregion

            // Select
            var q = query.Select(d => new RejectedUnsafeConditionItemViewModel()
            {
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
                RejectedBy = d.RejectedBy,
                RejectedDate = d.RejectedDate,
                ReasonForRejection = d.ReasonForRejection,
            });

            // Order
            if (!string.IsNullOrEmpty(request.OrderBy))
            {
                q = q.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }
            else
            {
                q = q.OrderByDescending(o => o.Date);
            }

            var totalCount = query.Count();
            var listItems = q.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new PaginatedResult<RejectedUnsafeConditionItemViewModel>(pageIndex, pageSize, totalCount, listItems);
        }
    }
}
