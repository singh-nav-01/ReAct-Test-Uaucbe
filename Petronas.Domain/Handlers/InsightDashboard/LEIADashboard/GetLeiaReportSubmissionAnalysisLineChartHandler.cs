using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant.UAUC;

namespace Petronas.Domain.Handlers.InsightDashboard.LEIADashboard
{
    public class GetLeiaReportSubmissionAnalysisLineChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetLeiaReportSubmissionAnalysisLineChartCommand, LeiaReportSubmissionAnalysisLineChartViewModel>
    {
        public GetLeiaReportSubmissionAnalysisLineChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
              base(unitOfWork, signInManager)
        {
        }

        public async Task<LeiaReportSubmissionAnalysisLineChartViewModel> ExecuteAsync(GetLeiaReportSubmissionAnalysisLineChartCommand request)
        {
            var currentDate = request.EndDate ?? DateTime.Now;// new DateTime(2021, 12, 05) - data test ;
            var previous28Day = currentDate.AddDays(-28);

            var currentTwoWeeks = currentDate.Date.AddDays(1).AddDays(-14);
            var previousTwoWeeks = currentTwoWeeks.AddDays(-14);

            request.StartDate = previousTwoWeeks;
            request.EndDate = currentDate;

            await this.UpdateHierachyToRequestAsync(request);

            request.IsCurrentUser = true;

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    ObservationDateTime = d.ObservationDateTime,
                    ReportId = d.Id,
                    Status = d.Status,
                    IsStaff = d.IsStaff,

                    BuId = d.BuId,
                    OpuId = d.MDEnterpriseId,
                    LocationId = d.LocationId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    IsHideForUAUC = d.Location.IsHideForUAUC,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    IsSafeAct = d.IsSafeAct,
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsWFH = d.IsWFH,
                    Reporter = d.Reporter,
                    ReporterId = d.ReporterId,
                    IsNearMiss = d.IsNearMiss,
                    SubmittedDate = d.SubmittedDate
                });

            #region Filter
            query = query.Where(d => d.Status != WorkflowStatus.UAUCReportWorkflowStatus.Draft);
            query = query.Where(d => d.IsHideForUAUC != true);

            if (request.StartDate != null)
            {
                var startDate = request.StartDate.Value.Date;
                query = query.Where(d => d.SubmittedDate >= startDate);
            }
            if (request.EndDate != null)
            {
                var toDate = request.EndDate.Value.Date.AddDays(1).AddSeconds(-1);
                query = query.Where(d => d.SubmittedDate <= toDate);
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
                query = query.Where(d => request.OpuLeafIds.Contains(d.OpuId) || request.OpuLeafIds.Contains(d.OpuPdtId.Value));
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

            if (!string.IsNullOrEmpty(request.CompanyOid))
            {
                query = query.Where(x => x.CompanyOid == request.CompanyOid);
            }

            if (request.SubDepartmentId.HasValue)
            {
                query = query.Where(x => x.SubDepartmentId == request.SubDepartmentId.Value);
            }

            if (request.IsAisc)
            {
                query = query.Where(x => x.AiscObservationSource != null);
            }

            if (request.IsCurrentUser)
            {
                query = query.Where(x => x.ReporterId == _signInManager.CurrentUserId);
            }
            #endregion

            var userName = query.Select(x => x.Reporter).FirstOrDefault();

            var grpQuery = await query
                         .Select(grp => new
                         {
                             ReporterId = grp.ReporterId,
                             Reporter = grp.Reporter,
                             ObservationDateTime = grp.ObservationDateTime
                         })
                         .ToListAsync();

            var totalCurrentTwoWeeks = grpQuery.Count(s => s.ObservationDateTime >= currentTwoWeeks
                                                          && s.ObservationDateTime <= currentDate.Date.AddDays(1).AddSeconds(-1));

            var totalPreviousTwoWeeks = grpQuery.Count(s => s.ObservationDateTime >= previousTwoWeeks
                                                            && s.ObservationDateTime < currentTwoWeeks);

            var results = new LeiaReportSubmissionAnalysisLineChartViewModel();
            results.Items = new List<HighlightRiskActivityLineChartModel>()
            {
                new HighlightRiskActivityLineChartModel()
                {
                    Name = "Current 2 Weeks ("
                            + currentTwoWeeks.ToString("dd/MM/yyyy") + " - "
                            + currentDate.Date.AddDays(1).AddSeconds(-1).ToString("dd/MM/yyyy")
                            + ")",
                    Value = totalCurrentTwoWeeks,
                },
                new HighlightRiskActivityLineChartModel()
                {
                    Name = "Previous 2 Weeks ("
                            + previousTwoWeeks.ToString("dd/MM/yyyy") + " - "
                            + currentTwoWeeks.AddDays(-1).ToString("dd/MM/yyyy")
                            + ")",
                    Value = totalPreviousTwoWeeks,
                },
            };
            return results;
        }
    }
}
