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
    public class GetLeiaReportSubmissionAnalysisHandler : BaseInsightDashboardHandler, ICommandHandler<GetLeiaReportSubmissionAnalysisCommand, LeiaReportSubmissionAnalysisViewModel>
    {
        public GetLeiaReportSubmissionAnalysisHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<LeiaReportSubmissionAnalysisViewModel> ExecuteAsync(GetLeiaReportSubmissionAnalysisCommand request)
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

            var listTotalSubmitByObservation = GetTotalSubmissionByObservation(query);

            //query = this.ApplyFilter(query, request);
            #region Filter
            query = query.Where(d => d.Status != WorkflowStatus.UAUCReportWorkflowStatus.Draft);
            query = query.Where(d => d.IsHideForUAUC != true);

            if (request.StartDate != null)
            {
                var fromDate = request.StartDate.Value.Date;
                query = query.Where(d => d.SubmittedDate >= fromDate);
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
                         .Where(x => x.ReporterId.HasValue && x.Reporter != null)
                         .GroupBy(x => x.ReporterId)
                         .Select(grp => new
                         {
                             ReporterId = grp.Key,
                             LstObservationDateTime = grp.Select(t => new
                             {
                                 t.ObservationDateTime
                             })
                         })
                         .ToListAsync();


            var dataQuery = grpQuery.Select(x =>
            {
                var data = new LeiaTrendingOnZetoViolationViewModel
                {
                    Name = userName,
                };

                var totalCurrentTwoWeeks = x.LstObservationDateTime
                                                .Where(s => s.ObservationDateTime >= currentTwoWeeks && s.ObservationDateTime <= currentDate.Date.AddDays(1).AddSeconds(-1))
                                                .Count();
                var totalPreviousTwoWeeks = x.LstObservationDateTime
                                                .Where(s => s.ObservationDateTime >= previousTwoWeeks && s.ObservationDateTime < currentTwoWeeks)
                                                .Count();

                Nullable<decimal> value = null;

                if (totalPreviousTwoWeeks > 0)
                {
                    value = totalPreviousTwoWeeks != 0 ? Math.Round((decimal)(totalCurrentTwoWeeks - totalPreviousTwoWeeks) / totalPreviousTwoWeeks * 100, 0) : 0;

                    if (value < 0)
                    {
                        value *= -1;
                        data.Type = Constant.LeiaDashboard.Decrease;
                    }
                    else
                    {
                        data.Type = Constant.LeiaDashboard.Increase;
                    }
                }

                data.Value = value.HasValue ? value.Value : value;

                return data;

            })
            .OrderByDescending(x => x.Type)
            .ThenByDescending(x => x.Value)
            .ThenBy(x => x.Name)
            .ThenBy(x => x.Category)
            .ToList();

            var results = new LeiaReportSubmissionAnalysisViewModel
            {
                ReportSubmissionAnalysis = dataQuery.FirstOrDefault(),
                ListTotalSubmitByObservation = listTotalSubmitByObservation,
            };

            return results;
        }

        private List<TotalSubmissionByObservation> GetTotalSubmissionByObservation(IQueryable<UAUCInsightDto> query)
        {
            var listTotalSubmitByObservation = new List<TotalSubmissionByObservation>();

            var queryFindSubmit = query.Where(x => x.ReporterId == this._signInManager.CurrentUserId);

            var startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var endDate = DateTime.Now;

            queryFindSubmit = queryFindSubmit.Where(d => d.Status != WorkflowStatus.UAUCReportWorkflowStatus.Draft);

            var data = queryFindSubmit.Where(x => x.SubmittedDate >= startDate && x.SubmittedDate <= endDate);

            var safeAct = data.Where(x => x.IsSafeAct == true);
            var unsafeAct = data.Where(x => x.IsUnsafeAct == true).ToList();
            var unsafeCondition = data.Where(x => x.IsUnsafeCondition == true).ToList();
            var wfh = data.Where(x => x.IsWFH == true).ToList();
            var nearMiss = data.Where(x => x.IsNearMiss == true).ToList();

            if (safeAct != null && safeAct.Any())
                listTotalSubmitByObservation.Add(new TotalSubmissionByObservation
                {
                    ObservationName = Constant.UAUC.EnumerationItemName.HazardClassification.SafeAct,
                    TotalValue = safeAct.Count(),
                });

            if (unsafeAct != null && unsafeAct.Any())
                listTotalSubmitByObservation.Add(new TotalSubmissionByObservation
                {
                    ObservationName = Constant.UAUC.EnumerationItemName.HazardClassification.UnsafeAct,
                    TotalValue = unsafeAct.Count(),
                });

            if (unsafeCondition != null && unsafeCondition.Any())
                listTotalSubmitByObservation.Add(new TotalSubmissionByObservation
                {
                    ObservationName = Constant.UAUC.EnumerationItemName.HazardClassification.UnsafeCondition,
                    TotalValue = unsafeCondition.Count(),
                });

            if (wfh != null && wfh.Any())
                listTotalSubmitByObservation.Add(new TotalSubmissionByObservation
                {
                    ObservationName = Constant.UAUC.EnumerationItemName.HazardClassification.WorkFromHome,
                    TotalValue = wfh.Count(),
                });

            if (nearMiss != null && nearMiss.Any())
                listTotalSubmitByObservation.Add(new TotalSubmissionByObservation
                {
                    ObservationName = Constant.UAUC.EnumerationItemName.HazardClassification.NearMiss,
                    TotalValue = nearMiss.Count(),
                });

            return listTotalSubmitByObservation;
        }
    }
}
