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
    public class ExportExcelUAUCByLevelMultipleTabHandler : BaseExportExcelHandler, ICommandHandler<ExportExcelUAUCByLevelMultipleTabCommand, UAUCByLevelExportExcelMultipleTabViewModel>
    {
        public ExportExcelUAUCByLevelMultipleTabHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<UAUCByLevelExportExcelMultipleTabViewModel> ExecuteAsync(ExportExcelUAUCByLevelMultipleTabCommand request)
        {
            var xlWorkbook = new XLWorkbook();

            string levelName = GetLevelName(request);
            string fileName = $"{levelName}_UAUCByLevel_{DateTime.Now.ToString("yyyyMMdd")}.xlsx";
            var fileDownload = new FileDownloadViewModel()
            {
                FileName = fileName,
                FileStream = new MemoryStream()
            };
            await this.UpdateHierachyToRequestMultipleTabAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new BaseFilterExportExcelModel()
                {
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
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsSafeAct = d.IsSafeAct,
                    AiscObservationSource = d.AiscObservationSource,
                });

            query = query.Where(d => d.IsNearMiss == false);

            query = this.ApplySearchFilter(query, request);

            //#region filter by Tab Name
            //switch (request.TabName)
            //{
            //    case Constant.UAUCInsight.TabName.CORPORATION:
            //    case Constant.UAUCInsight.TabName.BU:
            //        break;
            //    case Constant.UAUCInsight.TabName.OPU:
            //        if (request.SubBuId != null)
            //            query = query.Where(d => request.ChildLocationLeafIds.Contains(d.OpuId.Value));
            //        else
            //            query = query.Where(d => d.LocationId == request.ChildLocationId || request.ChildLocationLeafIds.Contains(d.LocationId.Value));
            //        break;
            //}
            //#endregion

            #region filter by Child Tab
            switch (request.HazardClassification)
            {
                case Constant.UAUC.HazardClassification.UnsafeAct:
                    query = query.Where(d => d.IsUnsafeAct);
                    break;
                case Constant.UAUC.HazardClassification.UnsafeCondition:
                    query = query.Where(d => d.IsUnsafeCondition);
                    break;
                case Constant.UAUC.HazardClassification.SafeAct:
                    query = query.Where(d => d.IsSafeAct);
                    break;
                default:
                    break;
            }
            #endregion

            query = query.OrderBy(o => o.ReferenceNo);
            var finalQuery = SelectFieldsExport(query);
            var listReports = finalQuery.ToList();
            //this.MappingChecklistNames(listReports);

            // Foreach to search for multy enterprise
            foreach (var item in request.Tabset)
            {
                var listItems = FilterByTabName(request, listReports, item);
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

            var result = new UAUCByLevelExportExcelMultipleTabViewModel
            {
                FileName = fileDownload.FileName,
                FileStream = fileDownload.FileStream
            };
            return result;
        }
    }
}
