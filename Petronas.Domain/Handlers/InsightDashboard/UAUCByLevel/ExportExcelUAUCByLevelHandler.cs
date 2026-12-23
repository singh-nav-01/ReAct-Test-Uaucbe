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
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class ExportExcelUAUCByLevelHandler : BaseExportExcelHandler, ICommandHandler<UAUCByLevelExportExcelCommand, UAUCByLevelExportExcelViewModel>
    {
        public ExportExcelUAUCByLevelHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<UAUCByLevelExportExcelViewModel> ExecuteAsync(UAUCByLevelExportExcelCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery(t => !t.IsSafeAct)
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

                    SubmittedActionItems = d.ActionItems.Where(a => a.Status != Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Draft
                                                        && a.Status != Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionVerified
                                                        && a.Status != Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionCancelled),
                    HasActionItem = d.ActionItems.Any(),
                    AiscObservationSource = d.AiscObservationSource,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                });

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

            query = this.ApplySearchFilter(query, request);

            #region filter by Tab Name
            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                case Constant.UAUCInsight.TabName.BU:
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    if (request.SubBuId != null)
                        query = query.Where(d => d.OpuId == request.ChildLocationId || request.ChildLocationLeafIds.Contains(d.OpuId));
                    else
                        query = query.Where(d => d.LocationId == request.ChildLocationId || request.ChildLocationLeafIds.Contains(d.LocationId.Value));
                    break;
            }
            #endregion

            #region filter by Child Tab
            var fromOverdueDate = DateTime.Today;
            var toOverdueDate = DateTime.Today.AddDays(request.OverdueDateRange).AddDays(1).AddSeconds(-1);
            var fromDate = DateTime.Today.AddDays(-request.DateRange);
            var toDate = DateTime.Today.AddDays(1).AddSeconds(-1);
            switch (request.ReportCategory)
            {
                case Constant.UAUCInsight.ChildTabCode.Overdue:
                    query = query.Where(d => d.SubmittedActionItems.Any(a => a.DueDate < fromOverdueDate));
                    break;
                case Constant.UAUCInsight.ChildTabCode.OverdueLowerOrEqualDay:
                    query = query.Where(d => d.SubmittedActionItems.Any(a => fromOverdueDate <= a.DueDate && a.DueDate <= toOverdueDate));
                    break;
                case Constant.UAUCInsight.ChildTabCode.OverdueGreatDay:
                    query = query.Where(d => d.SubmittedActionItems.Any(a => a.DueDate > toOverdueDate));
                    break;
                case Constant.UAUCInsight.ChildTabCode.ClosedWithActionItem:
                    query = query.Where(d => d.Status == Constant.UAUC.UAUCReportStatus.Closed && d.HasActionItem);
                    break;
                case Constant.UAUCInsight.ChildTabCode.ClosedWithoutActionItem:
                    query = query.Where(d => d.Status == Constant.UAUC.UAUCReportStatus.Closed && !d.HasActionItem);
                    break;
                default:
                    break;
            }
            #endregion

            query = query.OrderBy(o => o.ReferenceNo);
            var finalQuery = SelectFieldsExport(query);
            var searchResult = finalQuery.ToList();
            //this.MappingOtherObservers(searchResult);
            //this.MappingChecklistNames(searchResult);

            // 2. Convert Model => Parent Datatable (And use HeaderAttribute to "ColumnName")
            var filterTableResult = CommonHelper.ConvertListToDataTableWithPosition(searchResult, typeof(ExcelHeaderAttribute));
            string levelName = GetLevelName(request);
            var excel = CreateExcelFile(levelName, "UAUCByLevel", filterTableResult);
            var result = new UAUCByLevelExportExcelViewModel
            {
                FileName = excel.FileName,
                FileStream = excel.FileStream
            };

            return result;
        }
    }
}
