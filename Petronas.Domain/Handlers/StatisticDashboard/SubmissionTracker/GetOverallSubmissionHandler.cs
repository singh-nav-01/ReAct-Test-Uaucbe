using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.StatisticDashboard;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard.SubmissionTracker
{
    public class GetOverallSubmissionHandler : BaseStatisticDashboardHandler, ICommandHandler<GetOverallSubmissionCommand, List<OverallSubmissionViewModel>>
    {
        public GetOverallSubmissionHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<List<OverallSubmissionViewModel>> ExecuteAsync(GetOverallSubmissionCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var users = unitOfWork.UserRepository.GetQuery(true)
                               .Select(x => new UAUCStatisticSearchEnterprise
                               {
                                   UserId = x.Id,
                                   ListEnterpriseId = x.MDEnterpriseUserMappings.Select(e => e.MDEnterpriseId),
                               });
            var totalUser = 0;

            if (request.LocationId.HasValue)
            {
                var lstEnterpriseId = users.SelectMany(x => x.ListEnterpriseId).ToList();

                var userMappings = unitOfWork.MDLocationRepository.GetQuery(true)
                               .Where(x => lstEnterpriseId.Contains(x.MDEnterpriseId))
                               .Select(x => new UAUCStatisticSearchEnterprise
                               {
                                   LocationId = x.Id,
                                   MDEnterpriseId = x.MDEnterpriseId,
                                   ListUserId = x.MDEnterprise.MdEnterpriseUserMappings.Select(u => u.UserId),
                               });

                userMappings = this.ApplyFiterEnterprise(userMappings, request);

                totalUser = await userMappings.Select(x => x.ListUserId).Distinct().CountAsync();
            }
            else
            {
                users = this.ApplyFiterEnterprise(users, request);
                totalUser = await users.Select(x => x.UserId).Distinct().CountAsync();
            }

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCStatisticDto()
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

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SponsoringDepartmentName = d.SponsoringDepartment.Name,
                    SubDepartmentId = d.SubDepartmentId,
                    SubDepartmentName = d.SubDepartment.Name,
                    OracleCompanyName = d.OracleCompanyName,
                    IsSafeAct = d.IsSafeAct,
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsWFH = d.IsWFH,
                    Reporter = d.Reporter,
                    ReporterId = d.ReporterId,
                    IsNearMiss = d.IsNearMiss,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsFromMobile = d.IsFromMobile,
                    IsGeneratedByPublicForm = d.IsGeneratedByPublicForm
                });

            query = query.Where(x => x.IsNearMiss == false);

            query = this.ApplyFilter(query, request);

            query = query.Where(x => x.ReporterId.HasValue && x.Reporter != null);

            var draftSubmit = query.Where(x => x.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft);

            var nonDraftSubmit = query.Where(x => x.Status != Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft);

            var totalUserSubmitUAUC = await nonDraftSubmit.Select(x => x.Reporter)
                                           .Distinct()
                                           .CountAsync();

            var totalSubmitByDepartment = await nonDraftSubmit.Where(x => !string.IsNullOrEmpty(x.SponsoringDepartmentName) || 
                                                                        !string.IsNullOrEmpty(x.SubDepartmentName) || 
                                                                        !string.IsNullOrEmpty(x.OracleCompanyName))
                                                .Select(x => x.Reporter)
                                                .Distinct()
                                                .CountAsync();

            var totalRecordSubmit = await nonDraftSubmit.CountAsync(x => x.IsUnsafeAct || x.IsUnsafeCondition || x.IsSafeAct || x.IsWFH);

            var totalUserNotSubmitUAUC = totalUser - totalUserSubmitUAUC;

            var totalNotSubmitByDepartment = await draftSubmit.Where(x => !string.IsNullOrEmpty(x.SponsoringDepartmentName) ||
                                                                        !string.IsNullOrEmpty(x.SubDepartmentName) ||
                                                                        !string.IsNullOrEmpty(x.OracleCompanyName))
                                                                .Select(x => x.Reporter)
                                                                .Distinct()
                                                                .CountAsync();

            var totalRecordNotSubmit = await draftSubmit.CountAsync(x => x.IsUnsafeAct || x.IsUnsafeCondition || x.IsSafeAct || x.IsWFH);

            return new List<OverallSubmissionViewModel>
            {
                new OverallSubmissionViewModel
                {
                   Name = "Submitted",
                   Color = "#134a9a",
                   Title = totalUser > 0 ?   $"{totalUserSubmitUAUC} ({((double)totalUserSubmitUAUC / totalUser * 100):F1}%)" : $"{totalUserSubmitUAUC}",
                   Value = totalUserSubmitUAUC,
                   TotalSubmitByDepartment = totalSubmitByDepartment,
                   TotalSubmitter = totalUserSubmitUAUC,
                   TotalRecord = totalRecordSubmit,
                },
                new OverallSubmissionViewModel
                {
                   Name = "Not Yet Submitted",
                   Color = "#04bac9",
                   Title = totalUser > 0 ?   $"{totalUserNotSubmitUAUC} ({((double)totalUserNotSubmitUAUC / totalUser * 100):F1}%)" : $"{totalUserNotSubmitUAUC}",
                   Value = totalUserNotSubmitUAUC,
                   TotalSubmitByDepartment = totalNotSubmitByDepartment,
                   TotalSubmitter = totalUserNotSubmitUAUC,
                   TotalRecord = totalRecordNotSubmit,
                },
            };
        }
    }
}
