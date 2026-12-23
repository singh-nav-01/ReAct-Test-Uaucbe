using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetRejectedUnsafeConditionColumnChartHandler : BaseInsightDashboardHandler, ICommandHandler<GetRejectedUnsafeConditionColumnChartCommand, RejectedUnsafeConditionColumnChartViewModel>
    {
        public GetRejectedUnsafeConditionColumnChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<RejectedUnsafeConditionColumnChartViewModel> ExecuteAsync(GetRejectedUnsafeConditionColumnChartCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightDto()
                {
                    Status = d.Status,
                    ObservationDateTime = d.ObservationDateTime,

                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,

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
            // filter by status Pending Endorsement
            query = query.Where(d => d.IsHideForUAUC != true);
            query = query.Where(d => !d.IsWFH);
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

            var result = new RejectedUnsafeConditionColumnChartViewModel();
            result.Items = new List<RejectedUnsafeConditionColumnChartModel>()
            {
                new RejectedUnsafeConditionColumnChartModel()
                {
                    Name = Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury,
                    Value = groupDateItems.Where(x => x.IllnessInjury == true).Sum(x => x.Count)
                },
                new RejectedUnsafeConditionColumnChartModel()
                {
                    Name = Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion,
                    Value = groupDateItems.Where(x => x.FireExplosion == true).Sum(x => x.Count)
                },
                new RejectedUnsafeConditionColumnChartModel()
                {
                    Name = Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort,
                    Value = groupDateItems.Where(x => x.Lopc == true).Sum(x => x.Count)
                },
                new RejectedUnsafeConditionColumnChartModel()
                {
                    Name = Constant.UAUCInsight.PotentialIncidentCategory.NonPotentialIncidents,
                    Value = groupDateItems.Where(x => x.IllnessInjury != true && x.FireExplosion != true && x.Lopc != true).Sum(x => x.Count)
                }
            };

            //#region Fake Data
            //var items = new List<RejectedUnsafeConditionColumnChartModel>
            //{
            //    new RejectedUnsafeConditionColumnChartModel
            //    {
            //        Name = "Illness/Injury",
            //        Value = 60,
            //        Color = "#1C2C73"
            //    },
            //    new RejectedUnsafeConditionColumnChartModel
            //    {
            //        Name = "Fire/Explosion",
            //        Value = 10,
            //        Color = "#00A19C"
            //    },
            //    new RejectedUnsafeConditionColumnChartModel
            //    {
            //        Name = "LOPC",
            //        Value = 79,
            //        Color = "#CFCADE"
            //    },
            //    new RejectedUnsafeConditionColumnChartModel
            //    {
            //        Name = "Others",
            //        Value = 55,
            //        Color = "#7985CB"
            //    }
            //};

            //var result = new RejectedUnsafeConditionColumnChartViewModel
            //{
            //    Items = items
            //};
            //#endregion

            return result;
        }
    }
}
