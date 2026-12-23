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
    public class SearchPotentialIncidentByLevelHandler : BaseInsightDashboardHandler, ICommandHandler<SearchPotentialIncidentByLevelCommand, PaginatedResult<PotentialIncidentItemByLevelViewModel>>
    {
        public SearchPotentialIncidentByLevelHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PaginatedResult<PotentialIncidentItemByLevelViewModel>> ExecuteAsync(SearchPotentialIncidentByLevelCommand request)
        {
            var pageIndex = request.PageNumber;
            var pageSize = request.PageSize;

            await this.UpdateHierachyToRequestAsync(request);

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
                    IllnessInjury = d.Analytic.IllnessInjury,
                    FireExplosion = d.Analytic.FireExplosion,
                    Lopc = d.Analytic.Lopc,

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

                    // Sub Category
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
            query = query.Where(d => d.IllnessInjury == true || d.FireExplosion == true || d.Lopc == true);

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

            switch (request.TabName)
            {
                case Constant.UAUCInsight.TabName.CORPORATION:
                case Constant.UAUCInsight.TabName.BU:
                    break;
                case Constant.UAUCInsight.TabName.OPU:
                    if (request.SubBuId != null)
                        query = query.Where(d => d.OpuId == request.ChildLocationId
                                                || (d.OpuId.HasValue && request.ChildLocationLeafIds.Contains(d.OpuId.Value)));
                    else
                        query = query.Where(d => d.LocationId == request.ChildLocationId || request.ChildLocationLeafIds.Contains(d.LocationId.Value));
                    break;
            }

            #endregion

            var q = query.Select(d => new PotentialIncidentItemByLevelViewModel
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

                IllnessInjury = d.IllnessInjury,
                FireExplosion = d.FireExplosion,
                Lopc = d.Lopc,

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

            return new PaginatedResult<PotentialIncidentItemByLevelViewModel>(pageIndex, pageSize, totalCount, listItems);
        }
    }
}
