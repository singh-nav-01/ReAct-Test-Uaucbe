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
    public class ExportExcelPotentialIncidentByLevelMultipleTabHandler : BaseExportExcelHandler, ICommandHandler<ExportExcelPotentialIncidentByLevelMultipleTabCommand, ExportExcelPotentialIncidentByLevelMultipleTabViewModel>
    {
        public ExportExcelPotentialIncidentByLevelMultipleTabHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<ExportExcelPotentialIncidentByLevelMultipleTabViewModel> ExecuteAsync(ExportExcelPotentialIncidentByLevelMultipleTabCommand request)
        {
            var xlWorkbook = new XLWorkbook();

            string levelName = GetLevelName(request);
            string fileName = $"{levelName}_PotentialIncidentByLevel_{DateTime.Now.ToString("yyyyMMdd")}.xlsx";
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

                    // Sub Category
                    FireCategory = d.UAUCAnalyticSubcategory.FireCategory,
                    FireCauses = d.UAUCAnalyticSubcategory.FireCauses,
                    LopcCategory = d.UAUCAnalyticSubcategory.LopcCategory,
                    LopcSubcategories = d.UAUCAnalyticSubcategory.LopcSubcategories,
                    AiscObservationSource = d.AiscObservationSource,
                });

            query = query.Where(d => d.IsNearMiss == false);
            query = query.Where(d => d.IllnessInjury == true || d.FireExplosion == true || d.Lopc == true);

            switch (request.PotentialIncidentCategory)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    query = query.Where(d => d.FireExplosion == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    query = query.Where(d => d.Lopc == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
                    query = query.Where(d => d.IllnessInjury == true);
                    break;
                default:
                    break;
            }
            switch (request.Category)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
                    query = query.Where(x => x.IllnessInjury == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    query = query.Where(x => x.FireExplosion == true);
                    if (!string.IsNullOrEmpty(request.PotentialIncidentSubCategory))
                    {
                        query = query.Where(x => x.FireCategory == request.PotentialIncidentSubCategory);
                    }
                    switch (request.SubCategory)
                    {
                        case Constant.UAUCInsight.PIFireExplosionSubCategory.FireCategory:
                            query = query.Where(x => x.FireCategory == request.SubCategoryName);
                            break;
                        case Constant.UAUCInsight.PIFireExplosionSubCategory.FireCauses:
                            query = query.Where(x => x.FireCauses == request.SubCategoryName);
                            break;
                    }
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    query = query.Where(x => x.Lopc == true);
                    switch (request.PotentialIncidentSubCategory)
                    {
                        case Constant.UAUCInsight.PotentialIncidentSubCategory.SlightLOPC:
                            query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.AlreadyLOPC);
                            break;
                        case Constant.UAUCInsight.PotentialIncidentSubCategory.PotentialLOPC:
                            query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.PotentialLOPC);
                            break;
                        case Constant.UAUCInsight.PotentialIncidentSubCategory.Others:
                            query = query.Where(x => string.IsNullOrEmpty(x.LopcCategory));
                            break;
                    }
                    switch (request.SubCategory)
                    {
                        case Constant.UAUCInsight.PotentialIncidentSubCategory.SlightLOPC:
                            query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.AlreadyLOPC);
                            break;
                        case Constant.UAUCInsight.PotentialIncidentSubCategory.PotentialLOPC:
                            query = query.Where(x => x.LopcCategory == Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.PotentialLOPC);
                            break;
                    }
                    if (!string.IsNullOrEmpty(request.SubCategoryName))
                        query = query.Where(x => x.LopcSubcategories == request.SubCategoryName);
                    break;
            }

            query = this.ApplySearchFilter(query, request);

            #region Filter by tab name
            //switch (request.TabName)
            //{
            //    case Constant.UAUCInsight.TabName.CORPORATION:
            //    case Constant.UAUCInsight.TabName.BU:
            //        break;
            //    case Constant.UAUCInsight.TabName.OPU:
            //        query = query.Where(d => d.LocationId == request.ChildLocationId || request.ChildLocationLeafIds.Contains(d.LocationId.Value));
            //        break;
            //}
            #endregion
            var temp = request.LocationLeafIds;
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

            var result = new ExportExcelPotentialIncidentByLevelMultipleTabViewModel
            {
                FileName = fileDownload.FileName,
                FileStream = fileDownload.FileStream
            };
            return result;
        }
    }
}
