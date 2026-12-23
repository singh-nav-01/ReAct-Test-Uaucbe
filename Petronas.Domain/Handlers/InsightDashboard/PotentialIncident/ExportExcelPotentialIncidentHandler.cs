using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Helpers.CustomAttributes;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class ExportExcelPotentialIncidentHandler : BaseExportExcelHandler, ICommandHandler<PotentialIncidentExportExcelCommand, PotentialIncidentExportExcelViewModel>
    {
        public ExportExcelPotentialIncidentHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PotentialIncidentExportExcelViewModel> ExecuteAsync(PotentialIncidentExportExcelCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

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

                    ParentChecklistIds = d.UAUCReportChecklists.Select(c => c.ParentChecklistId),

                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,

                    FireCategory = d.UAUCAnalyticSubcategory.FireCategory,
                    FireCauses = d.UAUCAnalyticSubcategory.FireCauses,
                    LopcCategory = d.UAUCAnalyticSubcategory.LopcCategory,
                    LopcSubcategories = d.UAUCAnalyticSubcategory.LopcSubcategories,
                    AiscObservationSource = d.AiscObservationSource,
                });

            // Filter
            query = query.Where(d => d.IsNearMiss == false);
            switch (request.Category)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
                    query = query.Where(x => x.IllnessInjury == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    {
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
                    }
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    {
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
            }
            if (request.OrganizationId != null)
            {
                switch (request.TabName)
                {
                    case Constant.UAUCInsight.TabName.CORPORATION:
                        query = query.Where(d => d.BuId == request.OrganizationId);
                        break;
                    case Constant.UAUCInsight.TabName.BU:
                        query = query.Where(d => d.OpuId == request.OrganizationId);
                        break;
                    case Constant.UAUCInsight.TabName.OPU:
                        var leafLocationIds = request.ChildLocations.Where(x => x.Id == request.OrganizationId).SelectMany(x => x.LeafLocationIds);
                        if (leafLocationIds.Any())
                            query = query.Where(d => d.LocationId == request.OrganizationId || leafLocationIds.Contains(d.LocationId.Value));
                        else
                            query = query.Where(d => d.LocationId == request.OrganizationId);
                        break;
                }
            }

            if (request.ParentChecklistId != null)
                query = query.Where(d => d.ParentChecklistIds.Contains(request.ParentChecklistId));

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

            query = ApplySearchFilter(query, request);
            query = query.OrderBy(o => o.ReferenceNo);
            var finalQuery = SelectFieldsExport(query);
            var searchResult = finalQuery.ToList();
            //this.MappingOtherObservers(searchResult);
            //this.MappingChecklistNames(searchResult);

            // 2. Convert Model => Parent Datatable (And use HeaderAttribute to "ColumnName")
            var filterTableResult = CommonHelper.ConvertListToDataTableWithPosition(searchResult, typeof(ExcelHeaderAttribute));
            string levelName = GetLevelName(request);
            var excel = CreateExcelFile(levelName, "PotentialIncident", filterTableResult);
            var result = new PotentialIncidentExportExcelViewModel
            {
                FileName = excel.FileName,
                FileStream = excel.FileStream
            };

            return result;
        }
    }
}
