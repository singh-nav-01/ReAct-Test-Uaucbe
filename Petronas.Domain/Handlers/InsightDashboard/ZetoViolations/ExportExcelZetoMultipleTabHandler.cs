using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Helpers.CustomAttributes;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class ExportExcelZetoMultipleTabHandler : BaseExportExcelHandler, ICommandHandler<ExportExcelZetoMultipleTabCommand, ExportExcelZetoMultipleTabViewModel>
    {
        public ExportExcelZetoMultipleTabHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<ExportExcelZetoMultipleTabViewModel> ExecuteAsync(ExportExcelZetoMultipleTabCommand request)
        {
            var xlWorkbook = new XLWorkbook();

            string levelName = GetLevelName(request);
            string fileName = $"{levelName}_ZetoViolations_{DateTime.Now.ToString("yyyyMMdd")}.xlsx";
            var fileDownload = new FileDownloadViewModel()
            {
                FileName = fileName,
                FileStream = new MemoryStream()
            };

            await this.UpdateHierachyToRequestMultipleTabAsync(request);

            // Get Non-ZetoId first => Query Timeout
            var nonZetoId = unitOfWork.UAUCAnalyticZetoRepository.GetQuery(d => d.ZetoDescription == Constant.UAUCInsight.PotentialZeto.NonAZeto).Select(d => d.Id).FirstOrDefault();

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new BaseFilterExportExcelModel()
                {
                    Report = d,
                    Id = d.Id,
                    ReferenceNo = d.ReportNo,
                    Observation = d.Observation,
                    ObservationType = d.HazardClassification,
                    ParentChecklistNames = d.ParentChecklistNames, // binding Classification
                    Description = d.HazardDescription,
                    StopWork = d.StopWork,
                    SWALevel = d.Level.Name,
                    SWACategory = d.SWACategory.Name,
                    SWAPermitNo = d.PtwNumber,
                    TypeOfSubmission = d.TypeOfSubmission,
                    ObserverInsertedBy = new ExportExcelUserInforModel()
                    {
                        Name = d.InsertedBy.DisplayName,
                        Email = d.InsertedBy.Email
                    },
                    ObserverReporterId = d.ReporterId != null ?
                         new ExportExcelUserInforModel()
                         {
                             Name = d.ReporterUser.DisplayName,
                             Email = d.ReporterUser.Email
                         } : null,
                    ObserverReporter = new ExportExcelUserInforModel()
                    {
                        Name = d.Reporter,
                        Email = string.Empty
                    },
                    //HasOtherObservers = d.UAUCReportOtherObservers.Any(),
                    Company = d.Company,
                    OracleCompanyName = d.OracleCompanyName,
                    Department = d.Department,
                    //SponsoringDepartment = d.SponsoringDepartment.Name,
                    ObservationDateTime = d.ObservationDateTime,
                    SubmissionDateTime = d.SubmittedDate,
                    BusinessUnit = d.Bu.Name,
                    Opu = d.Opu.Name,
                    ParentLocation = d.Location.LocationParent.Name,
                    Location = d.Location.Name,
                    ExactLocation = d.ExactLocation,
                    Status = d.Status,
                    EndorserName = d.EndorserUser.DisplayName,
                    ActivityNames = d.ActivityNames,
                    //RejectedBy = d.RejectedBy.DisplayName,
                    RejectedDateTime = d.RejectedDate,
                    ReasonForRejection = d.ReasonForRejection,
                    AnalyticDuplicate = d.Analytic.Duplicate,
                    IsNearMiss = d.IsNearMiss,
                    AnalyticUniquelyRejected = d.Analytic.UniquelyRejected,
                    PotentialZeTo = d.Analytic.PotentialZeto.ZetoDescription,
                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,
                    ActionTaken = d.CorrectionImmediateAction,
                    AnalyticSafe = d.AnalyticSafe,

                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,

                    PotentialZetoId = d.Analytic.PotentialZetoId,
                    AiscObservationSource = d.AiscObservationSource,
                });

            // Filter
            query = query.Where(d => d.IsNearMiss == false);
            if (request.IsMisc)
                query = query.Where(d => d.IsActiveMisc);
            query = query.Where(d => d.PotentialZetoId != null && d.PotentialZetoId != nonZetoId); // Change for Query NonZeto Timeout
            if (request.PotentialZetoId != null)
                query = query.Where(d => d.PotentialZetoId == request.PotentialZetoId);

            switch (request.PotentialIncidentCategory)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
                    query = query.Where(d => d.IllnessInjury == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    query = query.Where(d => d.FireExplosion == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    query = query.Where(d => d.Lopc == true);
                    break;
                default:
                    break;
            }

            if (!string.IsNullOrEmpty(request.IssueCategory) && !string.IsNullOrEmpty(request.IssueName))
            {
                string filterIssue = $";{request.IssueName};";
                switch (request.IssueCategory)
                {
                    case Constant.UAUCInsight.PreprocessingCategory.Issue:
                        query = query.Where(d => d.Report.AnalyticPreprocessing.Issue.Contains(filterIssue));
                        break;
                    case Constant.UAUCInsight.PreprocessingCategory.Entity:
                        query = query.Where(d => d.Report.AnalyticPreprocessing.Entity.Contains(filterIssue));
                        break;
                    case Constant.UAUCInsight.PreprocessingCategory.SpecLocation:
                        query = query.Where(d => d.Report.AnalyticPreprocessing.SpecLocation.Contains(filterIssue));
                        break;
                    case Constant.UAUCInsight.PreprocessingCategory.Activity:
                        query = query.Where(d => d.Report.AnalyticPreprocessing.Activity.Contains(filterIssue));
                        break;
                    case Constant.UAUCInsight.PreprocessingCategory.People:
                        query = query.Where(d => d.Report.AnalyticPreprocessing.People.Contains(filterIssue));
                        break;
                    default:
                        break;
                }
            }

            query = this.ApplySearchFilter(query, request);

            query = query.OrderBy(o => o.ReferenceNo);
            var finalQuery = SelectFieldsExport(query);
            var searchResult = finalQuery.ToList();
            //this.MappingOtherObservers(searchResult);
            //this.MappingChecklistNames(searchResult);

            // Foreach to search for multy enterprise
            foreach (var item in request.Tabset)
            {
                var listItems = FilterByTabName(request, searchResult, item);
                var filterTableResult = CommonHelper.ConvertListToDataTable(listItems, typeof(ExcelHeaderAttribute));
                try
                {
                    xlWorkbook.Worksheets.Add(filterTableResult, item.Organization);
                }
                catch (ArgumentException e)
                {
                    xlWorkbook.Worksheets.Add(filterTableResult, item.Organization.Substring(0, 31));
                }
            }
            // End loop

            xlWorkbook.SaveAs(fileDownload.FileStream);
            fileDownload.FileStream.Position = 0;

            var result = new ExportExcelZetoMultipleTabViewModel
            {
                FileName = fileDownload.FileName,
                FileStream = fileDownload.FileStream
            };
            return result;
        }
    }
}
