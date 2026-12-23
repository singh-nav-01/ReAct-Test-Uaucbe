using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Helpers.CustomAttributes;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.StatisticDashboard;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard.SubmissionTracker
{
    public class ExportExcelOverallSubmissionHandler : BaseStatisticDashboardHandler, ICommandHandler<ExportExcelOverallSubmissionCommand, ExportExcelOverallSubmissionViewModel>
    {
        public ExportExcelOverallSubmissionHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<ExportExcelOverallSubmissionViewModel> ExecuteAsync(ExportExcelOverallSubmissionCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var userQuery = unitOfWork.UserRepository.GetQuery(true);

            IEnumerable<Guid> lstUserId = Enumerable.Empty<Guid>();

            if (request.LocationId.HasValue)
            {
                var lstEnterpriseId = userQuery.SelectMany(x => x.MDEnterpriseUserMappings.Select(u => u.MDEnterpriseId))
                                        .ToList();

                var userMappings = unitOfWork.MDLocationRepository.GetQuery(true)
                               .Where(x => lstEnterpriseId.Contains(x.MDEnterpriseId))
                               .Select(x => new UAUCStatisticSearchEnterprise
                               {
                                   LocationId = x.Id,
                                   MDEnterpriseId = x.MDEnterpriseId,
                                   ListUserId = x.MDEnterprise.MdEnterpriseUserMappings.Select(u => u.UserId),
                               });

                userMappings = this.ApplyFiterEnterprise(userMappings, request);

                lstUserId = userMappings.SelectMany(x => x.ListUserId).Distinct();
            }
            else
            {
                var users = userQuery
                           .Select(x => new UAUCStatisticSearchEnterprise
                           {
                               UserId = x.Id,
                               ListEnterpriseId = x.MDEnterpriseUserMappings.Select(e => e.MDEnterpriseId),
                           });
                users = this.ApplyFiterEnterprise(users, request);

                lstUserId = users.Select(x => x.UserId).Distinct();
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

                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SponsoringDepartmentName = d.SponsoringDepartment.Name,
                    OracleCompanyName = d.OracleCompanyName,
                    SubDepartmentId = d.SubDepartmentId,
                    SubDepartmentName = d.SubDepartment.Name,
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

            var lstReportDraft = query.Where(x => x.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft)
                                      .GroupBy(x => new { x.Reporter, x.ReporterId, x.SponsoringDepartmentName, x.SubDepartmentName, x.OracleCompanyName, x.IsGeneratedByPublicForm, x.IsFromMobile })
                                      .Select(grp => new
                                      {
                                          Reporter = grp.Key.Reporter,
                                          ReporterId = grp.Key.ReporterId,
                                          SponsoringDepartmentName = grp.Key.SponsoringDepartmentName,
                                          SubDepartmentName = grp.Key.SubDepartmentName,
                                          OracleCompanyName = grp.Key.OracleCompanyName,
                                          TotalUnsafeAct = grp.Count(x => x.IsUnsafeAct),
                                          TotalUnsafeCondition = grp.Count(x => x.IsUnsafeCondition),
                                          TotalSafeAct = grp.Count(x => x.IsSafeAct),
                                          TotalWorkFromHome = grp.Count(x => x.IsWFH),
                                          grp.Key.IsGeneratedByPublicForm,
                                          grp.Key.IsFromMobile
                                      });

            var lstUserNotSubmit = userQuery.Join(lstReportDraft,
                                               user => user.Id,
                                               report => report.ReporterId,
                                               (user, report) => new OveralSubmissionModel
                                               {
                                                   Reporter = report.Reporter,
                                                   ReporterEmail = user.Email,
                                                   DepartmentName = report.SponsoringDepartmentName,
                                                   SubDepartmentName = report.SubDepartmentName,
                                                   OracleCompanyName = report.OracleCompanyName,
                                                   Status = "Not Yet Submitted",
                                                   TotalUnsafeAct = report.TotalUnsafeAct,
                                                   TotalUnsafeCondition = report.TotalUnsafeCondition,
                                                   TotalSafeAct = report.TotalSafeAct,
                                                   TotalWorkFromHome = report.TotalWorkFromHome,
                                                   Total = (report.TotalUnsafeAct + report.TotalUnsafeCondition
                                                                                            + report.TotalSafeAct + report.TotalWorkFromHome),
                                                   ReportingChannel = report.IsFromMobile == true ? Constant.UAUC.ReportChannel.MobileApp : Constant.UAUC.ReportChannel.Web
                                               });

            var lstReportNotDraft = query.Where(x => x.Status != Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft)
                                      .GroupBy(x => new { x.Reporter, x.ReporterId, x.SponsoringDepartmentName, x.SubDepartmentName, x.OracleCompanyName, x.IsGeneratedByPublicForm, x.IsFromMobile })
                                      .Select(grp => new
                                      {
                                          Reporter = grp.Key.Reporter,
                                          ReporterId = grp.Key.ReporterId,
                                          SponsoringDepartmentName = grp.Key.SponsoringDepartmentName,
                                          SubDepartmentName = grp.Key.SubDepartmentName,
                                          OracleCompanyName = grp.Key.OracleCompanyName,
                                          TotalUnsafeAct = grp.Count(x => x.IsUnsafeAct),
                                          TotalUnsafeCondition = grp.Count(x => x.IsUnsafeCondition),
                                          TotalSafeAct = grp.Count(x => x.IsSafeAct),
                                          TotalWorkFromHome = grp.Count(x => x.IsWFH),
                                          grp.Key.IsGeneratedByPublicForm,
                                          grp.Key.IsFromMobile,
                                          ReportingChannel = grp.Key.IsGeneratedByPublicForm == true
                                                                        ? Constant.UAUC.ReportChannel.PublicForm
                                                                        : (grp.Key.IsFromMobile == true ? Constant.UAUC.ReportChannel.MobileApp : Constant.UAUC.ReportChannel.Web)
                                      });

            var lstUserSubmit = userQuery.Join(lstReportNotDraft,
                                               user => user.Id,
                                               report => report.ReporterId,
                                               (user, report) => new OveralSubmissionModel
                                               {
                                                   Reporter = report.Reporter,
                                                   ReporterEmail = user.Email,
                                                   DepartmentName =  report.SponsoringDepartmentName,
                                                   SubDepartmentName = report.SubDepartmentName,
                                                   OracleCompanyName = report.OracleCompanyName,
                                                   Status = "Submitted",
                                                   TotalUnsafeAct = report.TotalUnsafeAct,
                                                   TotalUnsafeCondition = report.TotalUnsafeCondition,
                                                   TotalSafeAct = report.TotalSafeAct,
                                                   TotalWorkFromHome = report.TotalWorkFromHome,
                                                   Total = (report.TotalUnsafeAct + report.TotalUnsafeCondition
                                                                                            + report.TotalSafeAct + report.TotalWorkFromHome),
                                                   ReportingChannel = report.IsGeneratedByPublicForm == true
                                                                        ? Constant.UAUC.ReportChannel.PublicForm
                                                                        : (report.IsFromMobile == true ? Constant.UAUC.ReportChannel.MobileApp : Constant.UAUC.ReportChannel.Web)
                                               });


            var lstSearchCriteria = await this.GetSheetSearchCriteria(request);

            var convertSearchCriteria = CommonHelper.ConvertListToDataTableWithPosition(lstSearchCriteria, typeof(ExcelHeaderAttribute));

            var lstUserNotYetSubmit = userQuery.Where(x => lstUserId.Contains(x.Id))
                                     .Select(x => new OveralSubmissionModel
                                     {
                                         Reporter = x.DisplayName,
                                         ReporterEmail = x.Email,
                                         DepartmentName = string.Empty,
                                         SubDepartmentName = string.Empty,
                                         OracleCompanyName = string.Empty,
                                         Status = "Not Yet Submitted",
                                         TotalUnsafeAct = 0,
                                         TotalUnsafeCondition = 0,
                                         TotalSafeAct = 0,
                                         TotalWorkFromHome = 0,
                                         Total = 0,
                                         ReportingChannel = string.Empty
                                     });

            var lstOveralSubmission = await lstUserSubmit.Union(lstUserNotYetSubmit)
                                                        .Union(lstUserNotSubmit)
                                                        .ToListAsync();

            var convertSubmissionByClassification = CommonHelper.ConvertListToDataTableWithPosition(lstOveralSubmission, typeof(ExcelHeaderAttribute));

            var fileDownload = new FileDownloadViewModel()
            {
                FileName = $"Export To excel - Overal Submission.xlsx",
                FileStream = new MemoryStream()
            };

            using (var xlWorkbook = new XLWorkbook())
            {
                xlWorkbook.Worksheets.Add(convertSearchCriteria, "Search Criteria");
                xlWorkbook.Worksheets.Add(convertSubmissionByClassification, "Overal Submission");

                xlWorkbook.SaveAs(fileDownload.FileStream);
                fileDownload.FileStream.Position = 0;
            }

            var result = new ExportExcelOverallSubmissionViewModel
            {
                FileName = fileDownload.FileName,
                FileStream = fileDownload.FileStream
            };

            return result;
        }
    }
}
