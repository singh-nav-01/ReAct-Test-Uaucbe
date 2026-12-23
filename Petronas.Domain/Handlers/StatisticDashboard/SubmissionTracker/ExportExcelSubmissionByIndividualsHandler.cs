using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Helpers;
using Petronas.Core.Helpers.CustomAttributes;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.StatisticDashboard;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard.SubmissionTracker
{
    public class ExportExcelSubmissionByIndividualsHandler : BaseStatisticDashboardHandler, ICommandHandler<ExportExcelSubmissionByIndividualsCommand, ExportExcelSubmissionByIndividualsViewModel>
    {
        public ExportExcelSubmissionByIndividualsHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<ExportExcelSubmissionByIndividualsViewModel> ExecuteAsync(ExportExcelSubmissionByIndividualsCommand request)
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

                    CompanyOid = d.CompanyOid,
                    OracleCompanyName = d.OracleCompanyName,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SponsoringDepartmentName = d.SponsoringDepartment.Name,
                    SubDepartmentId = d.SubDepartmentId,
                    SubDepartmentName = d.SubDepartment.Name,
                    IsSafeAct = d.IsSafeAct,
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsWFH = d.IsWFH,
                    Reporter = d.Reporter,
                    ReporterId = d.ReporterId,
                    ReportNo = d.ReportNo,
                    Observation = d.Observation,
                    CorrectionImmediateAction = d.CorrectionImmediateAction,
                    HazardClassification = d.HazardClassification,
                    IsNearMiss = d.IsNearMiss,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsFromMobile = d.IsFromMobile,
                    IsGeneratedByPublicForm = d.IsGeneratedByPublicForm
                });

            query = query.Where(x => x.IsNearMiss == false);

            query = this.ApplyFilter(query, request);

            var lstSearchCriteria = await this.GetSheetSearchCriteria(request);

            var convertSearchCriteria = CommonHelper.ConvertListToDataTableWithPosition(lstSearchCriteria, typeof(ExcelHeaderAttribute));

            var userQuery = unitOfWork.UserRepository.GetQuery(true);

            var joinedQuery = query.Where(x => x.ReporterId.HasValue && x.Reporter != null)
                                .Join(userQuery,
                                reportUauc => reportUauc.ReporterId.Value,
                                user => user.Id,
                                (reportUauc, user) => new
                                {
                                    reportUauc.Reporter,
                                    user.Email,
                                    reportUauc.OracleCompanyName,
                                    reportUauc.SponsoringDepartmentName,
                                    reportUauc.SubDepartmentName,
                                    reportUauc.IsUnsafeAct,
                                    reportUauc.IsUnsafeCondition,
                                    reportUauc.IsSafeAct,
                                    reportUauc.IsWFH,
                                    reportUauc.ReportNo,
                                    reportUauc.Observation,
                                    reportUauc.CorrectionImmediateAction,
                                    reportUauc.ObservationDateTime,
                                    reportUauc.Status,
                                    reportUauc.HazardClassification,
                                    reportUauc.IsGeneratedByPublicForm,
                                    reportUauc.IsFromMobile
                                });

            var lstSubmissionByClassification = (await joinedQuery
                                                .GroupBy(x => new { x.Reporter, x.Email, x.OracleCompanyName, x.SponsoringDepartmentName, x.SubDepartmentName, x.IsGeneratedByPublicForm, x.IsFromMobile })
                                                .ToListAsync())
                                                .Select(grp =>
                                                {
                                                    var totalUnSafeAct = grp.Count(x => x.IsUnsafeAct);
                                                    var totalUnSafeCondition = grp.Count(x => x.IsUnsafeCondition);
                                                    var totalSafeAct = grp.Count(x => x.IsSafeAct);
                                                    var totalWfh = grp.Count(x => x.IsWFH);

                                                    var total = totalUnSafeAct + totalUnSafeCondition + totalSafeAct + totalWfh;

                                                    return new SubmissionByClassificationModel
                                                    {
                                                        Reporter = grp.Key.Reporter,
                                                        ReporterEmail = grp.Key.Email,
                                                        OracleCompanyName = grp.Key.OracleCompanyName,
                                                        DepartmentName = grp.Key.SponsoringDepartmentName,
                                                        SubDepartmentName = grp.Key.SubDepartmentName,
                                                        TotalUnsafeAct = totalUnSafeAct,
                                                        TotalUnsafeCondition = totalUnSafeCondition,
                                                        TotalSafeAct = totalSafeAct,
                                                        TotalWorkFromHome = totalWfh,
                                                        Total = total,
                                                        ReportingChannel = UaucFunctionHelper.GetReportChannel(grp.Key.IsGeneratedByPublicForm, grp.Key.IsFromMobile)
                                                    };
                                                })
                                                .ToList();

            var convertSubmissionByClassification = CommonHelper.ConvertListToDataTableWithPosition(lstSubmissionByClassification, typeof(ExcelHeaderAttribute));

            var lstSubmissionByReferenceNo = (await joinedQuery
                                             .ToListAsync())
                                             .Select(x => new SubmissionByReferenceNoModel
                                             {
                                                 Reporter = x.Reporter,
                                                 ReporterEmail = x.Email,
                                                 OracleCompanyName = x.OracleCompanyName,
                                                 DepartmentName = x.SponsoringDepartmentName,
                                                 SubDepartmentName = x.SubDepartmentName,
                                                 ReferenceNo = x.ReportNo,
                                                 Observation = x.Observation,
                                                 CorrectionImmediateAction = x.CorrectionImmediateAction,
                                                 Classification = x.HazardClassification,
                                                 ObservationDate = x.ObservationDateTime.HasValue ? x.ObservationDateTime.Value.ToString("MM/dd/yyyy h:mm tt") : null,
                                                 ReportStatus = x.Status,
                                                 ReportingChannel = UaucFunctionHelper.GetReportChannel(x.IsGeneratedByPublicForm, x.IsFromMobile)
                                             })
                                             .ToList();

            var convertSubmissionByReferenceNo = CommonHelper.ConvertListToDataTableWithPosition(lstSubmissionByReferenceNo, typeof(ExcelHeaderAttribute));

            var fileDownload = new FileDownloadViewModel()
            {
                FileName = $"Export To excel - Submission by Inviduals.xlsx",
                FileStream = new MemoryStream()
            };

            using (var xlWorkbook = new XLWorkbook())
            {
                xlWorkbook.Worksheets.Add(convertSearchCriteria, "Search Criteria");
                xlWorkbook.Worksheets.Add(convertSubmissionByClassification, "Submission by Classification");
                xlWorkbook.Worksheets.Add(convertSubmissionByReferenceNo, "Submission by Reference No");

                xlWorkbook.SaveAs(fileDownload.FileStream);
                fileDownload.FileStream.Position = 0;
            }

            var result = new ExportExcelSubmissionByIndividualsViewModel
            {
                FileName = fileDownload.FileName,
                FileStream = fileDownload.FileStream
            };

            return result;
        }
    }
}
