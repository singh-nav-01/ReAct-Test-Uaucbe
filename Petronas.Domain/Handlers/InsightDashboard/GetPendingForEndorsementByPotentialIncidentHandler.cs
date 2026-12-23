using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetPendingForEndorsementByPotentialIncidentHandler : BaseInsightDashboardHandler, ICommandHandler<GetPendingForEndorsementByPotentialIncidentCommand, PendingForEndorsementByPotentialIncidentViewModel>
    {
        public GetPendingForEndorsementByPotentialIncidentHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<PendingForEndorsementByPotentialIncidentViewModel> ExecuteAsync(GetPendingForEndorsementByPotentialIncidentCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Status = d.Status,
                    SubmittedDate = d.SubmittedDate,
                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,

                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    SwaCategoryId = d.MDSWACategoryId,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    IsNearMiss = d.IsNearMiss,
                });

            query = query.Where(x => x.IsNearMiss == false);

            #region Filter
            // filter by status Pending Endorsement
            query = query.Where(d => d.IsHideForUAUC != true);
            query = query.Where(d => !d.IsWFH);
            query = query.Where(x => x.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement
                            || x.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval);

            var endOfThisDay = DateTime.Today.AddDays(1).AddSeconds(-1);
            query = query.Where(d => d.SubmittedDate <= EntityFunctions.AddDays(endOfThisDay, -request.PendingForMoreThanDay));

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
                query = query.Where(d => d.BuId == request.BuId);
            }
            if (request.OpuLeafIds.Any())
            {
                query = query.Where(d => request.OpuLeafIds.Contains(d.OpuId));
            }
            if (request.OpuId != null)
            {
                query = query.Where(d => d.OpuId == request.OpuId);
            }
            if (request.LocationId != null)
            {
                if (request.LocationLeafIds.Any())
                    query = query.Where(d => d.LocationId == request.LocationId || request.LocationLeafIds.Contains(d.LocationId.Value));
                else
                    query = query.Where(d => d.LocationId == request.LocationId);
            }
            if (!string.IsNullOrEmpty(request.CompanyOid))
            {
                query = query.Where(x => x.CompanyOid == request.CompanyOid);
            }
            if (request.SubDepartmentId.HasValue)
            {
                query = query.Where(x => x.SubDepartmentId == request.SubDepartmentId.Value);
            }
            #endregion

            var groupDateItems = query.GroupBy(d => new { d.IllnessInjury, d.FireExplosion, d.Lopc })
                .Select(grp => new UAUCInsightIncidentDateGroupDto()
                {
                    IllnessInjury = grp.Key.IllnessInjury,
                    FireExplosion = grp.Key.FireExplosion,
                    Lopc = grp.Key.Lopc,
                    Count = grp.Count()
                })
                .ToList();

            var result = new PendingForEndorsementByPotentialIncidentViewModel();
            result.Items = new List<PendingForEndorsementByPotentialIncidentModel>()
            {
                new PendingForEndorsementByPotentialIncidentModel()
                {
                    Name = Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury,
                    Value = groupDateItems.Where(x => x.IllnessInjury == true).Sum(x => x.Count)
                },
                new PendingForEndorsementByPotentialIncidentModel()
                {
                    Name = Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion,
                    Value = groupDateItems.Where(x => x.FireExplosion == true).Sum(x => x.Count)
                },
                new PendingForEndorsementByPotentialIncidentModel()
                {
                    Name = Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort,
                    Value = groupDateItems.Where(x => x.Lopc == true).Sum(x => x.Count)
                },
                new PendingForEndorsementByPotentialIncidentModel()
                {
                    Name = Constant.UAUCInsight.PotentialIncidentCategory.NonPotentialIncidents,
                    Value = groupDateItems.Where(x => x.IllnessInjury != true && x.FireExplosion != true && x.Lopc != true).Sum(x => x.Count)
                }
            };
            #region Fake Data
            //var result = new PendingForEndorsementByPotentialIncidentViewModel();
            //result.Items = new List<PendingForEndorsementByPotentialIncidentModel>() {
            //    new PendingForEndorsementByPotentialIncidentModel() { Name=  "Illness/Injury", Value = 50} ,
            //    new PendingForEndorsementByPotentialIncidentModel() { Name=  "Fire/Explosion", Value = 60} ,
            //    new PendingForEndorsementByPotentialIncidentModel() { Name=  "LOPC", Value = 70} ,
            //    new PendingForEndorsementByPotentialIncidentModel() { Name=  "Others", Value = 80}
            //    };
            #endregion

            return result;
        }
    }
}