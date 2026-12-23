using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class SearchHazardHandler : BaseInsightDashboardHandler, ICommandHandler<SearchHazardCommand, PaginatedResult<HazardItemViewModel>>
    {
        public SearchHazardHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PaginatedResult<HazardItemViewModel>> ExecuteAsync(SearchHazardCommand request)
        {
            var pageIndex = request.PageNumber;
            var pageSize = request.PageSize;

            await this.UpdateHierachyToRequestAsync(request);

            var queryUauc = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCInsightSearchDto()
                {
                    Report = d,
                    Id = d.Id,
                    ReportNo = d.ReportNo,
                    ObservationDateTime = d.ObservationDateTime,
                    Site = d.Location.Name,
                    Observation = d.Observation,
                    TypeOfSubmission = d.TypeOfSubmission,
                    ObserverInsertedBy = new ObserverViewModel()
                    {
                        UserId = d.InsertedById,
                        Name = d.InsertedBy.DisplayName,
                        HasImage = d.InsertedBy.ThumbnailPhoto != null,
                    },
                    ObserverReporterId = d.ReporterId != null ?
                        new ObserverViewModel()
                        {
                            UserId = d.ReporterId.Value,
                            Name = d.ReporterUser.DisplayName,
                            HasImage = d.ReporterUser.ThumbnailPhoto != null,
                        } : null,
                    ObserverReporter = new ObserverViewModel()
                    {
                        UserId = Guid.Empty,
                        Name = d.Reporter,
                        HasImage = false,
                    },
                    CorrectionImmediateAction = d.CorrectionImmediateAction,
                    ParentChecklistNames = d.ParentChecklistNames,

                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,

                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsSafeAct = d.IsSafeAct,

                    // Addition Fields
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    Status = d.Status,
                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                    AiscObservationSource = d.AiscObservationSource,
                    IsNearMiss = d.IsNearMiss,
                });

            queryUauc = queryUauc.Where(x => x.IsNearMiss == false);

            var mdCheckList = unitOfWork.MDCheckListRepository.GetQuery();

            if (!string.IsNullOrEmpty(request.ParentChecklistName))
                mdCheckList = mdCheckList.Where(x => x.Name.Contains(request.ParentChecklistName));

            var queryCheckList = unitOfWork.UAUCReportChecklistRepository.GetQuery()
                      .GroupBy(x => new { x.UAUCReportId, x.ParentChecklistId })
                      .Join(mdCheckList,
                      urc => urc.Key.ParentChecklistId,
                      c => c.Id,
                      (urc, c) => new { ParentChecklistName = c.Name, urc.Key.UAUCReportId });

            var mergeQuery = queryUauc.Join(queryCheckList,
                                uc => uc.Id,
                                qc => qc.UAUCReportId,
                                (uc, qc) => new UAUCInsightSearchDto
                                {
                                    Report = uc.Report,
                                    Id = uc.Id,
                                    ReportNo = uc.ReportNo,
                                    ObservationDateTime = uc.ObservationDateTime,
                                    Site = uc.Site,
                                    Observation = uc.Observation,
                                    TypeOfSubmission = uc.TypeOfSubmission,
                                    ObserverInsertedBy = uc.ObserverInsertedBy,
                                    ObserverReporterId = uc.ObserverReporterId,
                                    ObserverReporter = uc.ObserverReporter,
                                    CorrectionImmediateAction = uc.CorrectionImmediateAction,
                                    ParentChecklistNames = uc.ParentChecklistNames,

                                    IllnessInjury = uc.IllnessInjury,
                                    FireExplosion = uc.FireExplosion,
                                    Lopc = uc.Lopc,

                                    IsUnsafeAct = uc.IsUnsafeAct,
                                    IsUnsafeCondition = uc.IsUnsafeCondition,
                                    IsSafeAct = uc.IsSafeAct,

                                    // Addition Fields
                                    IsWFH = uc.IsWFH,
                                    IsStaff = uc.IsStaff,
                                    Status = uc.Status,
                                    IsHideForUAUC = uc.IsHideForUAUC,
                                    LocationId = uc.LocationId,
                                    OpuId = uc.OpuId,
                                    BuId = uc.BuId,
                                    LocationPdtId = uc.LocationPdtId,
                                    OpuPdtId = uc.OpuPdtId,
                                    BuPdtId = uc.BuPdtId,
                                    CompanyOid = uc.CompanyOid,
                                    SponsoringDepartmentId = uc.SponsoringDepartmentId,
                                    SubDepartmentId = uc.SubDepartmentId,
                                    AiscObservationSource = uc.AiscObservationSource,
                                    IsNearMiss = uc.IsNearMiss,
                                });

            mergeQuery = this.ApplySearchFilter(mergeQuery, request);

            switch (request.PotentialIncidentCategory)
            {
                case Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury:
                    mergeQuery = mergeQuery.Where(d => d.IllnessInjury == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion:
                    mergeQuery = mergeQuery.Where(d => d.FireExplosion == true);
                    break;
                case Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort:
                    mergeQuery = mergeQuery.Where(d => d.Lopc == true);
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
                        mergeQuery = mergeQuery.Where(d => d.Report.AnalyticPreprocessing.Issue.Contains(filterIssue));
                        break;
                    case Constant.UAUCInsight.PreprocessingCategory.Entity:
                        mergeQuery = mergeQuery.Where(d => d.Report.AnalyticPreprocessing.Entity.Contains(filterIssue));
                        break;
                    case Constant.UAUCInsight.PreprocessingCategory.SpecLocation:
                        mergeQuery = mergeQuery.Where(d => d.Report.AnalyticPreprocessing.SpecLocation.Contains(filterIssue));
                        break;
                    case Constant.UAUCInsight.PreprocessingCategory.Activity:
                        mergeQuery = mergeQuery.Where(d => d.Report.AnalyticPreprocessing.Activity.Contains(filterIssue));
                        break;
                    case Constant.UAUCInsight.PreprocessingCategory.People:
                        mergeQuery = mergeQuery.Where(d => d.Report.AnalyticPreprocessing.People.Contains(filterIssue));
                        break;
                    default:
                        break;
                }
            }

            // When user click on bar chart
            switch (request.HazardClassification) // Don't filter Hazard, because wrong type between Checklist and Report
            {
                case Constant.UAUC.HazardClassification.UnsafeAct:
                    mergeQuery = mergeQuery.Where(d => d.IsUnsafeAct);
                    break;
                case Constant.UAUC.HazardClassification.UnsafeCondition:
                    mergeQuery = mergeQuery.Where(d => d.IsUnsafeCondition);
                    break;
                case Constant.UAUC.HazardClassification.SafeAct:
                    mergeQuery = mergeQuery.Where(d => d.IsSafeAct);
                    break;
                default:
                    break;
            }

            //if (request.ParentChecklistId != null)
            //    query = query.Where(x => x.ParentChecklistIds.Contains(request.ParentChecklistId));
            //if (!string.IsNullOrEmpty(request.ParentChecklistName))
            //    query = query.Where(x => x.ParentChecklistNames.Contains(";" + request.ParentChecklistName + ";"));

            var q = mergeQuery.Select(d => new HazardItemViewModel
            {
                ReferenceNo = d.ReportNo,
                Date = d.ObservationDateTime,
                Site = d.Site,
                ParentChecklistNames = d.ParentChecklistNames,
                Observation = d.Observation,
                TypeOfSubmission = d.TypeOfSubmission,
                ObserverInsertedBy = d.ObserverInsertedBy,
                ObserverReporterId = d.ObserverReporterId,
                ObserverReporter = d.ObserverReporter,
                Action = d.CorrectionImmediateAction,
            });

            #region Order

            if (!string.IsNullOrEmpty(request.OrderBy))
            {
                q = q.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }
            else
            {
                q = q.OrderByDescending(o => o.Date);
            }

            #endregion

            var totalCount = q.Count();
            var listItems = q.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new PaginatedResult<HazardItemViewModel>(pageIndex, pageSize, totalCount, listItems);
        }
    }
}
