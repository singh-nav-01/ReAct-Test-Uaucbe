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
    public class ExportExcelStopWorkHandler : BaseExportExcelHandler, ICommandHandler<StopWorkExportExcelCommand, StopWorkExportExcelViewModel>
    {
        public ExportExcelStopWorkHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<StopWorkExportExcelViewModel> ExecuteAsync(StopWorkExportExcelCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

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
                    PtwRelated = d.PtwRelated,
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
                    LevelId = d.LevelId,
                    SwaCategoryId = d.MDSWACategoryId,
                    AiscObservationSource = d.AiscObservationSource,
                });

            // Filter
            query = query.Where(d => d.IsNearMiss == false);
            query = query.Where(d => d.StopWork == true);
            //query = query.Where(d => d.SwaCategoryId != null);
            if (request.LevelId != null)
                query = query.Where(d => d.LevelId == request.LevelId);
            if (request.SwaCategoryId != null)
                query = query.Where(d => d.SwaCategoryId == request.SwaCategoryId);
            if (request.PtwRelated != null)
                query = query.Where(d => d.PtwRelated == request.PtwRelated);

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
            query = query.OrderBy(o => o.ReferenceNo);
            var finalQuery = this.SelectFieldsExportForStopWork(query);
            var searchResult = finalQuery.ToList();
            //this.MappingOtherObservers(searchResult);
            //this.MappingChecklistNames(searchResult);

            // 2. Convert Model => Parent Datatable (And use HeaderAttribute to "ColumnName")
            var filterTableResult = CommonHelper.ConvertListToDataTableWithPosition(searchResult, typeof(ExcelHeaderAttribute));
            string levelName = GetLevelName(request);
            var excel = CreateExcelFile(levelName, "StopWork", filterTableResult);
            var result = new StopWorkExportExcelViewModel
            {
                FileName = excel.FileName,
                FileStream = excel.FileStream
            };

            return result;
        }

        protected IQueryable<StopWorkAuthoritiesExportExcelModel> SelectFieldsExportForStopWork(IQueryable<BaseFilterExportExcelModel> query)
        {
            var queryResult = query.Select(d => new StopWorkAuthoritiesExportExcelModel
            {
                Id = d.Id, // For Map Other Observers
                ReferenceNo = d.ReferenceNo,
                Observation = d.Observation,
                ObservationType = d.ObservationType,
                ParentChecklistNames = d.ParentChecklistNames,
                Description = d.Description,
                StopWork = d.StopWork,

                SWALevel = d.SWALevel,
                SWACategory = d.SWACategory,
                PtwRelated = d.PtwRelated, // Addition field
                SWAPermitNo = d.SWAPermitNo,
                ActionTaken = d.ActionTaken,

                TypeOfSubmission = d.TypeOfSubmission,
                ObserverInsertedBy = d.ObserverInsertedBy,
                ObserverReporterId = d.ObserverReporterId,
                ObserverReporter = d.ObserverReporter,
                Company = d.Company,
                Department = d.Department,
                ObservationDateTime = d.ObservationDateTime,
                SubmissionDateTime = d.SubmissionDateTime,
                BusinessUnit = d.BusinessUnit,
                Opu = d.Opu,
                ParentLocation = d.ParentLocation,
                Location = d.Location,
                ExactLocation = d.ExactLocation,
                Status = d.Status,
                EndorserName = d.EndorserName,
                ActivityNames = d.ActivityNames,
                RejectedDateTime = d.RejectedDateTime,
                ReasonForRejection = d.ReasonForRejection,
                AnalyticDuplicate = d.AnalyticDuplicate,
                IsNearMiss = d.IsNearMiss,
                AnalyticUniquelyRejected = d.AnalyticUniquelyRejected,
                PotentialZeTo = d.PotentialZeTo,
                IllnessInjury = d.IllnessInjury,
                FireExplosion = d.FireExplosion,
                Lopc = d.Lopc,
                AnalyticSafe = d.AnalyticSafe,

                LocationId = d.LocationId,
                OpuId = d.OpuId,
                BuId = d.BuId
            });

            return queryResult;
        }
    }
}
