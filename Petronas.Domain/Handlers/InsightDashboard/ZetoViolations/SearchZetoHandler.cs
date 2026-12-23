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
    public class SearchZetoHandler : BaseInsightDashboardHandler, ICommandHandler<SearchZetoCommand, PaginatedResult<ZetoItemViewModel>>
    {
        public SearchZetoHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork, signInManager)
        {
        }

        public async Task<PaginatedResult<ZetoItemViewModel>> ExecuteAsync(SearchZetoCommand request)
        {
            var pageIndex = request.PageNumber;
            var pageSize = request.PageSize;

            await this.UpdateHierachyToRequestAsync(request);

            // Get Non-ZetoId first => Query Timeout
            var nonZetoId = unitOfWork.UAUCAnalyticZetoRepository.GetQuery(d => d.ZetoDescription == Constant.UAUCInsight.PotentialZeto.NonAZeto).Select(d => d.Id).FirstOrDefault();

            var query = unitOfWork.UAUCReportRepository.GetQuery()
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
                    PotentialZetoId = d.Analytic.PotentialZetoId,
                    ZetoDescription = d.Analytic.PotentialZeto.ZetoDescription,  // Query Timeout. Need change solution
                    HasMiscZetoImage = d.Analytic.PotentialZeto.MiscImage != null,
                    IsActiveMisc = d.Analytic.PotentialZeto.IsActiveMisc,

                    // Addition Fields
                    Status = d.Status,
                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsWFH = d.IsWFH,
                    IsStaff = d.IsStaff,
                    LocationId = d.LocationId,
                    OpuId = d.MDEnterpriseId,
                    BuId = d.BuId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,

                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,
                    IsNearMiss = d.IsNearMiss,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                });

            // Filter
            query = query.Where(d => d.IsNearMiss == false);
            if (request.IsMisc)
                query = query.Where(d => d.IsActiveMisc);
            query = query.Where(d => d.PotentialZetoId != null && d.PotentialZetoId != nonZetoId); // Change for Query NonZeto Timeout
            //query = query.Where(d => d.ZetoDescription != Constant.UAUCInsight.PotentialZeto.NonAZeto); // Query Timeout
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

            query = ApplySearchFilter(query, request);

            // Select
            var q = query.Select(d => new ZetoItemViewModel()
            {
                ReferenceNo = d.ReportNo,
                Date = d.ObservationDateTime,
                Site = d.Site,
                ParentChecklistNames = d.ParentChecklistNames,
                ZetoViolation = new ZetoViolationModel()
                {
                    Id = d.PotentialZetoId,
                    Name = d.ZetoDescription,
                    HasMiscZetoImage = d.HasMiscZetoImage,
                    IsMisc = request.IsMisc
                },
                Observation = d.Observation,
                TypeOfSubmission = d.TypeOfSubmission,
                ObserverInsertedBy = d.ObserverInsertedBy,
                ObserverReporterId = d.ObserverReporterId,
                ObserverReporter = d.ObserverReporter,
                Action = d.CorrectionImmediateAction,

                // Export Excel
                LocationId = d.LocationId,
                OpuId = d.OpuId,
                BuId = d.BuId,
            });

            // Order
            if (!string.IsNullOrEmpty(request.OrderBy))
            {
                q = q.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }
            else
            {
                q = q.OrderByDescending(o => o.Date);
            }

            var totalCount = query.Count();
            var listItems = q.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new PaginatedResult<ZetoItemViewModel>(pageIndex, pageSize, totalCount, listItems);
        }
    }
}
