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
    public class SearchPotentialIncidentHandler : BaseInsightDashboardHandler, ICommandHandler<SearchPotentialIncidentCommand, PaginatedResult<PotentialIncidentItemViewModel>>
    {
        public SearchPotentialIncidentHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PaginatedResult<PotentialIncidentItemViewModel>> ExecuteAsync(SearchPotentialIncidentCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var pageIndex = request.PageNumber;
            var pageSize = request.PageSize;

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
                    ParentChecklistIds = d.UAUCReportChecklists.Select(cr => cr.ParentChecklistId),
                    ParentChecklistNames = d.ParentChecklistNames,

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

                    FireCategory = d.UAUCAnalyticSubcategory.FireCategory,
                    FireCauses = d.UAUCAnalyticSubcategory.FireCauses,
                    LopcCategory = d.UAUCAnalyticSubcategory.LopcCategory,
                    LopcSubcategories = d.UAUCAnalyticSubcategory.LopcSubcategories,
                    IsNearMiss = d.IsNearMiss,

                    CompanyOid = d.CompanyOid,
                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SubDepartmentId = d.SubDepartmentId,
                });

            query = query.Where(d => d.IsNearMiss == false);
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

            // Filter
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
            if (request.ParentChecklistId != null)
            {
                query = query.Where(d => d.ParentChecklistIds.Contains(request.ParentChecklistId));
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
            var q = query.Select(d => new PotentialIncidentItemViewModel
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

                // Hightlight Observation
                People = d.Report.AnalyticPreprocessing.People,
                Entity = d.Report.AnalyticPreprocessing.Entity,
                Issue = d.Report.AnalyticPreprocessing.Issue,
                SpecLocation = d.Report.AnalyticPreprocessing.SpecLocation,
                Activity = d.Report.AnalyticPreprocessing.Activity,

                FireCategory = d.FireCategory,
                FireCauses = d.FireCauses,
                LopcCategory = d.LopcCategory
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

            var totalCount = q.Count();
            var listItems = q.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new PaginatedResult<PotentialIncidentItemViewModel>(pageIndex, pageSize, totalCount, listItems);
        }
    }
}
