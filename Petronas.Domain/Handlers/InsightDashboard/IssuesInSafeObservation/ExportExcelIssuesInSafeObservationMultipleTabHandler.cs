using ClosedXML.Excel;
using Petronas.Core.Command;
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
    public class ExportExcelIssuesInSafeObservationMultipleTabHandler : BaseExportExcelHandler, ICommandHandler<ExportExcelIssuesInSafeObservationMultipleTabCommand, ExportExcelIssuesInSafeObservationMultipleTabViewModel>
    {
        public ExportExcelIssuesInSafeObservationMultipleTabHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<ExportExcelIssuesInSafeObservationMultipleTabViewModel> ExecuteAsync(ExportExcelIssuesInSafeObservationMultipleTabCommand request)
        {
            var xlWorkbook = new XLWorkbook();

            string levelName = GetLevelName(request);
            string fileName = $"{levelName}_IssuesInSafeObservation_{DateTime.Now.ToString("yyyyMMdd")}.xlsx";
            var fileDownload = new FileDownloadViewModel()
            {
                FileName = fileName,
                FileStream = new MemoryStream()
            };

            await this.UpdateHierachyToRequestMultipleTabAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery(x => x.AnalyticSafe.Id != null)
                .Select(d => new BaseFilterExportExcelModel()
                {
                    Id = d.Id,
                    ReferenceNo = d.ReportNo,
                    ObservationDateTime = d.ObservationDateTime,
                    Location = d.Location.Name,
                    Observation = d.Observation,
                    TypeOfSubmission = d.TypeOfSubmission,

                    ObservationType = d.HazardClassification,
                    ParentChecklistNames = d.ParentChecklistNames, // binding Classification
                    Description = d.HazardDescription,
                    StopWork = d.StopWork,
                    SWALevel = d.Level.Name,
                    SWACategory = d.SWACategory.Name,
                    SWAPermitNo = d.PtwNumber,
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
                    SubmissionDateTime = d.SubmittedDate,
                    BusinessUnit = d.Bu.Name,
                    Opu = d.Opu.Name,
                    ParentLocation = d.Location.LocationParent.Name,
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
                    LevelId = d.LevelId,
                    SwaCategoryId = d.MDSWACategoryId,
                    AiscObservationSource = d.AiscObservationSource,
                });

            // Filter
            query = ApplySearchFilter(query, request);
            if (request.IssueName != null)
            {
                query = query.Where(d => d.AnalyticSafe.Act1 == request.IssueName
                    || d.AnalyticSafe.Act2 == request.IssueName
                    || d.AnalyticSafe.Act3 == request.IssueName
                    || d.AnalyticSafe.Act4 == request.IssueName
                    || d.AnalyticSafe.Act5 == request.IssueName
                    || d.AnalyticSafe.Act6 == request.IssueName
                    || d.AnalyticSafe.Act7 == request.IssueName
                    || d.AnalyticSafe.Act8 == request.IssueName
                    || d.AnalyticSafe.Act9 == request.IssueName
                    || d.AnalyticSafe.Act10 == request.IssueName);
            }
            #region Filter by tab name
            //switch (request.TabName)
            //{
            //    case Constant.UAUCInsight.TabName.CORPORATION:
            //    case Constant.UAUCInsight.TabName.BU:
            //        break;
            //    case Constant.UAUCInsight.TabName.OPU:
            //        var leafLocationIds = request.ChildLocations.Where(x => x.Id == request.ChildLocationId).SelectMany(x => x.LeafLocationIds);
            //        if (leafLocationIds.Any())
            //            query = query.Where(d => d.LocationId == request.ChildLocationId || leafLocationIds.Contains(d.LocationId.Value));
            //        else
            //            query = query.Where(d => d.LocationId == request.ChildLocationId);
            //        break;
            //}


            #endregion Filter by tab name

            query = this.ApplySearchFilter(query, request);
            query = query.OrderBy(o => o.ReferenceNo);
            var finalQuery = SelectFieldsExport(query);
            var searchResult = finalQuery.ToList();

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

            var result = new ExportExcelIssuesInSafeObservationMultipleTabViewModel
            {
                FileName = fileDownload.FileName,
                FileStream = fileDownload.FileStream
            };
            return result;
        }
    }
}
