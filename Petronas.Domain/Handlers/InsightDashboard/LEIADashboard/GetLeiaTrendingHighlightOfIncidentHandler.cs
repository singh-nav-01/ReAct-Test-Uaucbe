using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant.UAUC;

namespace Petronas.Domain.Handlers.InsightDashboard.LEIADashboard
{
    public class GetLeiaTrendingHighlightOfIncidentHandler : BaseInsightDashboardHandler, ICommandHandler<GetLeiaTrendingHighlightOfIncidentCommand, LeiaTrendingHighlightOfIncidentViewModel>
    {
        public GetLeiaTrendingHighlightOfIncidentHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<LeiaTrendingHighlightOfIncidentViewModel> ExecuteAsync(GetLeiaTrendingHighlightOfIncidentCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightSearchDto()
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,

                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,

                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsSafeAct = d.IsSafeAct,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    LocationId = d.LocationId,
                    LocationName = d.Location.Name,
                    OpuId = d.MDEnterpriseId,
                    OpuName = d.Opu.Name,
                    BuId = d.BuId,
                    BuName = d.Bu.Name,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    ParentChecklistNames = d.ParentChecklistNames,
                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    AiscObservationSource = d.AiscObservationSource,
                    IsNearMiss = d.IsNearMiss,
                });

            query = query.Where(x => x.IsNearMiss == false);

            #region  filter
            //query = this.ApplySearchFilter(query, request);
            query = query.Where(x => x.IllnessInjury == true);
            query = query.Where(d => d.ObservationDateTime != null);
            query = query.Where(d => d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Endorsed
                                    || d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Approved
                                    || d.Status == WorkflowStatus.UAUCReportWorkflowStatus.Closed);
            query = query.Where(d => d.IsHideForUAUC != true);
            query = query.Where(d => !d.IsWFH);

            request.StartDate = DateTime.Now.AddYears(-1).Date;
            request.EndDate = request.StartDate.Value.AddDays(13).Date.AddDays(1).AddSeconds(-1);

            if (request.StartDate.HasValue)
                query = query.Where(x => x.ObservationDateTime.HasValue
                                            && EntityFunctions.TruncateTime(x.ObservationDateTime) >= request.StartDate);

            if (request.EndDate.HasValue)
                query = query.Where(x => x.ObservationDateTime.HasValue
                                            && EntityFunctions.TruncateTime(x.ObservationDateTime) <= request.EndDate);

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
            #endregion

            var grpQuery = query.GroupBy(grpCategory => grpCategory.ParentChecklistNames)
                .Select(grp => new
                {
                    ParentChecklistNames = grp.Key,
                    TotalParentChecklistName = grp.Count()
                })
                .OrderByDescending(x => x.TotalParentChecklistName)
                .ThenBy(x => x.ParentChecklistNames)
                .ToList();

            var result = grpQuery.OrderByDescending(x => x.TotalParentChecklistName)
                            .Select(x =>
                            {
                                return new LeiaTrendingHighlightOfIncidentViewModel
                                {
                                    ParentChecklistNames = x.ParentChecklistNames,
                                    Value = x.TotalParentChecklistName,
                                    StartDate = request.StartDate.Value.ToString("dd/MM/yyyy"),
                                    EndDate = request.EndDate.Value.ToString("dd/MM/yyyy"),
                                };
                            })
                            .FirstOrDefault();

            return result;
        }
    }
}
