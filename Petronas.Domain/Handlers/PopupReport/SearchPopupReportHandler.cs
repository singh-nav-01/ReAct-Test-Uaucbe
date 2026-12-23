using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Handlers.StatisticDashboard;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.UAUC;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class SearchPopupReportHandler : BaseStatisticDashboardHandler, ICommandHandler<UAUCReportSearchPopupCommand, PaginatedResult<PopupReportViewModel>>
    {
        public SearchPopupReportHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PaginatedResult<PopupReportViewModel>> ExecuteAsync(UAUCReportSearchPopupCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCStatisticDto()
                {
                    ObservationDateTime = d.ObservationDateTime,
                    IsWFH = d.IsWFH,
                    ReportId = d.Id,
                    Status = d.Status,
                    Department = d.Department,
                    ReporterId = d.ReporterId,
                    Reporter = d.Reporter,

                    BuId = d.BuId,
                    OpuId = d.MDEnterpriseId,
                    LocationId = d.LocationId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,
                    IsFromMobile = d.IsFromMobile,
                    IsGeneratedByPublicForm = d.IsGeneratedByPublicForm
                });

            if (request.IssueCategory == Constant.UAUCStatisticDashboard.PopupReportCategory.HighestDepartmentReporter
                || request.IssueCategory == Constant.UAUCStatisticDashboard.PopupReportCategory.HighestReporter)
            {
                query = query.Where(q => q.Status != null && q.Status != "");
            }

            query = this.ApplyFilter(query, request);

            var referenceUsers = unitOfWork.UserRepository.GetQuery();

            var uAucReportIds = new List<Guid>();

            switch (request.IssueCategory)
            {
                case Constant.UAUCStatisticDashboard.PopupReportCategory.CheckList:
                    if (request.IssueType == Constant.UAUC.EnumerationItemName.HazardClassification.SafeObservation)
                    {
                        request.IssueType = Constant.UAUC.EnumerationItemName.HazardClassification.SafeAct;
                    }

                    var uAucReportClQuery = unitOfWork.UAUCReportChecklistRepository.GetQuery();
                    var checkListTypeQuery = unitOfWork.MDCheckListRepository.GetQuery(true).Where(c => c.Type == request.IssueType);

                    var reportChecklistTypeQuery = from ucl in uAucReportClQuery
                                                   join q in query on ucl.UAUCReportId equals q.ReportId
                                                   join c in checkListTypeQuery on ucl.ChecklistId equals c.Id
                                                   select new
                                                   {
                                                       ChecklistId = ucl.ChecklistId,
                                                       ReportId = ucl.UAUCReportId,
                                                       ParentChecklistId = ucl.ParentChecklistId ?? ucl.ChecklistId,
                                                       ParentName = ucl.ParentChecklist.Name.Trim() ?? c.Name,
                                                       CheckListName = c.Name
                                                   };

                    var reportChecklistType = reportChecklistTypeQuery.ToList();
                    var checklistParentName = request.IssueName;

                    var lstValidChildChecklistName = reportChecklistType
                        .Where(c => c.ParentName == checklistParentName && c.ParentChecklistId != c.ChecklistId)
                        .Select(c => new { c.CheckListName })
                        .GroupBy(c => c.CheckListName)
                        .Select(c => c.Key);

                    uAucReportIds = reportChecklistType.Where(x => (x.ParentName == checklistParentName)
                                                                   || (x.ParentName == checklistParentName
                                                                   && lstValidChildChecklistName.Contains(x.CheckListName)))
                        .Select(x => x.ReportId).Distinct().ToList();
                    break;
                case Constant.UAUCStatisticDashboard.PopupReportCategory.HighestDepartmentReporter:
                    uAucReportIds = query.Where(q => q.Department == request.IssueName).Select(q => q.ReportId)
                        .ToList();
                    break;
                case Constant.UAUCStatisticDashboard.PopupReportCategory.HighestReporter:
                    if (request.IssueType == "Staff")
                    {
                        if (request.IssueId != null)
                        {
                            var reporterStaff = referenceUsers.FirstOrDefault(r => r.DisplayName == request.IssueName && r.Id == request.IssueId);
                            if (reporterStaff != null)
                            {
                                var reporterStaffId = reporterStaff.Id;
                                uAucReportIds = query.Where(q => q.ReporterId == reporterStaffId).Select(q => q.ReportId).ToList();
                            }
                        }
                    }
                    else
                    {
                        var reporterContractorName = request.IssueName;
                        if (request.IssueId != null)
                        {
                            var reporterContractorHasId = referenceUsers.FirstOrDefault(r => r.DisplayName == request.IssueName && r.Id == request.IssueId);

                            if (reporterContractorHasId != null)
                            {
                                var reporterContractorId = reporterContractorHasId.Id;
                                uAucReportIds = query.Where(q => q.ReporterId == reporterContractorId).Select(q => q.ReportId).ToList();
                            }
                        }
                        else
                        {
                            uAucReportIds = query.Where(q => q.Reporter == reporterContractorName).Select(q => q.ReportId).ToList();
                        }
                    }
                    break;
                case Constant.UAUCStatisticDashboard.PopupReportCategory.HighestDepartmentReporterWFH:
                    uAucReportIds = query.Where(q => q.Department == request.IssueName && q.IsWFH).Select(q => q.ReportId).ToList();
                    break;
                case Constant.UAUCStatisticDashboard.PopupReportCategory.HighestReporterWFH:
                    if (request.IssueType == "Staff")
                    {
                        if (request.IssueId != null)
                        {
                            var reporterStaff = referenceUsers.FirstOrDefault(r => r.DisplayName == request.IssueName && r.Id == request.IssueId);
                            if (reporterStaff != null)
                            {
                                var reporterStaffId = reporterStaff.Id;
                                uAucReportIds = query.Where(q => q.ReporterId == reporterStaffId && q.IsWFH).Select(q => q.ReportId).ToList();
                            }
                        }
                    }
                    else
                    {
                        var reporterContractorName = request.IssueName;
                        if (request.IssueId != null)
                        {
                            var reporterContractorHasId = referenceUsers.FirstOrDefault(r => r.DisplayName == request.IssueName && r.Id == request.IssueId);

                            if (reporterContractorHasId != null)
                            {
                                var reporterContractorId = reporterContractorHasId.Id;
                                uAucReportIds = query.Where(q => q.ReporterId == reporterContractorId && q.IsWFH).Select(q => q.ReportId).ToList();
                            }
                        }
                        else
                        {
                            uAucReportIds = query.Where(q => q.Reporter == reporterContractorName && q.IsWFH).Select(q => q.ReportId).ToList();
                        }
                    }
                    break;
            }

            var pageIndex = request.PageNumber;
            var uAucQuery = unitOfWork.UAUCReportRepository.GetQuery().Where(c => uAucReportIds.Contains(c.Id));
            var userQuery = unitOfWork.UserRepository.GetQuery(true);
            var joinedQuery = from q in uAucQuery
                              join u in userQuery on q.ReporterId equals u.Id into temp
                              from u in temp.DefaultIfEmpty()
                              select new PopupReportViewModel()
                              {
                                  ReferenceNo = q.ReportNo,
                                  Date = q.ObservationDateTime,
                                  Site = q.Location.Name,
                                  Category = q.UAUCReportChecklists.Select(cr => cr.ParentChecklist.Name).FirstOrDefault(),
                                  Observation = q.Observation,
                                  Observer = q.TypeOfSubmission == Constant.UAUC.SubmitReportType.SubmitOwnReport
                                            ? new PopupObserverViewModel()
                                            {
                                                UserId = q.InsertedById,
                                                Name = q.InsertedBy.DisplayName,
                                                HasImage = q.InsertedBy.ThumbnailPhoto != null,
                                            }
                                            : q.ReporterId != null
                                                ? unitOfWork.DataContext.Users.Where(us => us.Id == q.ReporterId)
                                                    .Select(us => new PopupObserverViewModel()
                                                    {
                                                        UserId = us.Id,
                                                        Name = us.DisplayName,
                                                        HasImage = us.ThumbnailPhoto != null,
                                                    })
                                                    .FirstOrDefault()
                                                : new PopupObserverViewModel()
                                                {
                                                    UserId = Guid.Empty,
                                                    Name = q.Reporter,
                                                    HasImage = false,
                                                },
                                  Action = (q.IsSafeAct || q.IsWFH) ? string.Empty : q.CorrectionImmediateAction,
                                  InsertedAt = q.InsertedAt,
                              };

            //Order
            if (string.IsNullOrEmpty(request.OrderBy))
            {
                joinedQuery = joinedQuery.OrderByDescending(o => o.InsertedAt);
            }
            else
            {
                joinedQuery = joinedQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }

            var result = await joinedQuery
             .Skip(pageIndex * request.PageSize)
             .Take(request.PageSize)
             .ToListAsync();

            var totalCount = await joinedQuery.CountAsync();
            return new PaginatedResult<PopupReportViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
