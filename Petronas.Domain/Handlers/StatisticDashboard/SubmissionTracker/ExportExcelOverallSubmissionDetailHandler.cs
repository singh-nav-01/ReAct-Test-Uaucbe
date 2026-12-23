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
    public class ExportExcelOverallSubmissionDetailHandler : BaseStatisticDashboardHandler, ICommandHandler<ExportExcelOverallSubmissionDetailCommand, ExportExcelOverallSubmissionDetailViewModel>
    {
        public ExportExcelOverallSubmissionDetailHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<ExportExcelOverallSubmissionDetailViewModel> ExecuteAsync(ExportExcelOverallSubmissionDetailCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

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
                    SubDepartmentId = d.SubDepartmentId,
                    SubDepartmentName = d.SubDepartment.Name,
                    OracleCompanyName = d.OracleCompanyName,

                    IsSafeAct = d.IsSafeAct,
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsWFH = d.IsWFH,
                    Reporter = d.Reporter,
                    ReporterId = d.ReporterId,
                    HasImage = d.InsertedBy.ThumbnailPhoto != null,
                    IsNearMiss = d.IsNearMiss,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsFromMobile = d.IsFromMobile,
                    IsGeneratedByPublicForm = d.IsGeneratedByPublicForm
                });

            query = query.Where(x => x.IsNearMiss == false);
            query = this.ApplyFilter(query, request);

            query = query.Where(x => x.ReporterId.HasValue && x.Reporter != null);

            var data = new List<OveralSubmissionByClassificationModel>();

            var lstSearchCriteria = await this.GetSheetSearchCriteria(request);

            var convertSearchCriteria = CommonHelper.ConvertListToDataTableWithPosition(lstSearchCriteria, typeof(ExcelHeaderAttribute));

            var userQuery = unitOfWork.UserRepository.GetQuery(true);

            if (request.IsSubmitted)
            {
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
                                         grp.Key.IsFromMobile
                                     });

                var lstUserSubmit = userQuery.Join(lstReportNotDraft,
                                                   user => user.Id,
                                                   report => report.ReporterId,
                                                   (user, report) => new OveralSubmissionByClassificationModel
                                                   {
                                                       Reporter = report.Reporter,
                                                       ReporterEmail = user.Email,
                                                       DepartmentName = report.SponsoringDepartmentName,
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

                data = await lstUserSubmit
                           .Select(grp => new OveralSubmissionByClassificationModel
                           {
                               Reporter = grp.Reporter,
                               ReporterEmail = grp.ReporterEmail,
                               DepartmentName = grp.DepartmentName,
                               SubDepartmentName = grp.SubDepartmentName,
                               OracleCompanyName= grp.OracleCompanyName,
                               Status = grp.Status,
                               TotalUnsafeAct = grp.TotalUnsafeAct,
                               TotalUnsafeCondition = grp.TotalUnsafeCondition,
                               TotalSafeAct = grp.TotalSafeAct,
                               TotalWorkFromHome = grp.TotalWorkFromHome,
                               Total = grp.Total,
                               ReportingChannel = grp.ReportingChannel
                           })
                           .ToListAsync();
            }
            else
            {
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

                var lstUserSubmitDraft = userQuery.Join(lstReportDraft,
                                                   user => user.Id,
                                                   report => report.ReporterId,
                                                   (user, report) => new OveralSubmissionByClassificationModel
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

                var totalCount = 0;
                IEnumerable<Guid> lstUserId = Enumerable.Empty<Guid>();

                #region Find List User base on Organization Hierachy

                var lstReportSubmitId = query.Where(x => x.Status != Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft)
                                                 .Select(x => x.ReporterId)
                                                 .ToList();

                userQuery = unitOfWork.UserRepository.GetQuery(true)
                                  .Where(x => !lstReportSubmitId.Contains(x.Id));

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

                    //totalCount = lstUserId.Count();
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

                    //totalCount = lstUserId.Count();
                }

                var lstUserNotYetSubmit = userQuery.Where(x => lstUserId.Contains(x.Id))
                                     .Select(x => new OveralSubmissionByClassificationModel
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
                #endregion

                var lstUserMerge = lstUserNotYetSubmit.Union(lstUserSubmitDraft);
                totalCount = lstUserMerge.Count();

                data = await lstUserMerge.ToListAsync();
            }

            var convertSubmissionByIndividual = CommonHelper.ConvertListToDataTableWithPosition(data, typeof(ExcelHeaderAttribute));

            var fileDownload = new FileDownloadViewModel()
            {
                FileName = $"Export To excel - Overal Submission Detail.xlsx",
                FileStream = new MemoryStream()
            };

            using (var xlWorkbook = new XLWorkbook())
            {
                xlWorkbook.Worksheets.Add(convertSearchCriteria, "Search Criteria");
                xlWorkbook.Worksheets.Add(convertSubmissionByIndividual, "Submission by Classification");

                xlWorkbook.SaveAs(fileDownload.FileStream);
                fileDownload.FileStream.Position = 0;
            }

            var result = new ExportExcelOverallSubmissionDetailViewModel
            {
                FileName = fileDownload.FileName,
                FileStream = fileDownload.FileStream
            };

            return result;
        }
    }
}
