using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.StatisticDashboard;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.StatisticDashboard;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.StatisticDashboard.SubmissionTracker
{
    public class GetOverallSubmissionDetailHandler : BaseStatisticDashboardHandler, ICommandHandler<OverallSubmissionDetailCommand, PaginatedResult<OverallSubmissionDetailViewModel>>
    {
        public GetOverallSubmissionDetailHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<PaginatedResult<OverallSubmissionDetailViewModel>> ExecuteAsync(OverallSubmissionDetailCommand request)
        {
            await this.UpdateHierachyToRequestAsync(request);

            var query = unitOfWork.UAUCReportRepository.GetQuery()
                .Select(d => new UAUCStatisticDto()
                {
                    ObservationDateTime = d.ObservationDateTime,
                    ReportId = d.Id,
                    Status = d.Status,
                    IsStaff = d.IsStaff,

                    BuId = d.BuId,
                    OpuId = d.MDEnterpriseId,
                    LocationId = d.LocationId,
                    LocationPdtId = d.LocationPdtId,
                    OpuPdtId = d.MDEnterprisePdtId,
                    BuPdtId = d.BuPdtId,

                    SponsoringDepartmentId = d.SponsoringDepartmentId,
                    SponsoringDepartmentName = d.SponsoringDepartment.Name,
                    SubDepartmentId = d.SubDepartmentId,
                    SubDepartmentName = d.SubDepartment.Name,
                    OracleCompanyName = d.OracleCompanyName,

                    IsSafeAct = d.IsSafeAct,
                    IsUnsafeAct = d.IsUnsafeAct,
                    IsUnsafeCondition = d.IsUnsafeCondition,
                    IsWFH = d.IsWFH,
                    Reporter = d.Reporter,
                    ReporterId = d.ReporterId,
                    HasImage = d.InsertedBy.ThumbnailPhoto != null,
                    IsNearMiss = d.IsNearMiss,

                    IsHideForUAUC = d.Location.IsHideForUAUC,
                    IsFromMobile = d.IsFromMobile,
                    IsGeneratedByPublicForm = d.IsGeneratedByPublicForm
                });

            query = query.Where(x => x.IsNearMiss == false);

            query = this.ApplyFilter(query, request);

            query = query.Where(x => x.ReporterId.HasValue && x.Reporter != null);

            if (request.IsSubmitted)
            {
                var lstUserSubmitNotDraft = query.Where(x => x.Status != Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft);

                var grpData = lstUserSubmitNotDraft
                          .GroupBy(x => new { x.Reporter, x.ReporterId, x.HasImage, x.SponsoringDepartmentName, x.SubDepartmentName, x.OracleCompanyName })
                          .Select(grp => new
                          {
                              Observer = grp.Key.Reporter,
                              ReporterId = grp.Key.ReporterId,
                              HasImage = grp.Key.HasImage,
                              DepartmentName = grp.Key.SponsoringDepartmentName,
                              OracleCompanyName = grp.Key.OracleCompanyName,
                              SubDepartmentName = grp.Key.SubDepartmentName,
                              TotalUnsafeAct = grp.Count(x => x.IsUnsafeAct),
                              TotalUnsafeCondition = grp.Count(x => x.IsUnsafeCondition),
                              TotalSafeAct = grp.Count(x => x.IsSafeAct),
                              TotalWorkFromHome = grp.Count(x => x.IsWFH),
                              Total = grp.Count(x => x.IsUnsafeAct) + grp.Count(x => x.IsUnsafeCondition) +
                                        grp.Count(x => x.IsSafeAct) + grp.Count(x => x.IsWFH),
                          });

                var totalCount = await grpData.CountAsync();

                if (string.IsNullOrEmpty(request.OrderBy))
                {
                    grpData = grpData.OrderByDescending(o => o.Observer);
                }
                else
                {
                    grpData = grpData.OrderByExtensition(request.OrderBy, request.OrderDirection);
                }

                var result = (await grpData
                            .Skip(request.PageNumber * request.PageSize)
                            .Take(request.PageSize)
                            .ToListAsync())
                            .Select(grp =>
                                    {
                                        var total = grp.TotalSafeAct + grp.TotalUnsafeAct
                                                    + grp.TotalUnsafeCondition + grp.TotalWorkFromHome;

                                        return new OverallSubmissionDetailViewModel
                                        {
                                            ObserverReporter = new Petronas.Domain.ViewModel.ObserverViewModel()
                                            {
                                                UserId = grp.ReporterId.Value,
                                                Name = grp.Observer,
                                                HasImage = grp.HasImage,
                                            },
                                            DepartmentName = grp.DepartmentName,
                                            OracleCompanyName = grp.OracleCompanyName,
                                            SubDepartmentName = grp.SubDepartmentName,
                                            TotalUnsafeAct = grp.TotalUnsafeAct,
                                            TotalUnsafeCondition = grp.TotalUnsafeCondition,
                                            TotalSafeAct = grp.TotalSafeAct,
                                            TotalWorkFromHome = grp.TotalWorkFromHome,
                                            Total = total
                                        };
                                    })
                            .ToList();

                return new PaginatedResult<OverallSubmissionDetailViewModel>(
                               request.PageNumber,
                               request.PageSize,
                               totalCount,
                               result);
            }
            else
            {
                var lstUserSubmitDraft = query.Where(x => x.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft)
                                              .GroupBy(x => new { x.Reporter, x.ReporterId, x.HasImage, x.SponsoringDepartmentName, x.SubDepartmentName, x.OracleCompanyName })
                                              .Select(grp => new OverallSubmissionDetailModel
                                              {
                                                  Observer = grp.Key.Reporter,
                                                  ReporterId = grp.Key.ReporterId.Value,
                                                  HasImage = grp.Key.HasImage,
                                                  DepartmentName = grp.Key.SponsoringDepartmentName,
                                                  OracleCompanyName = grp.Key.OracleCompanyName,
                                                  SubDepartmentName = grp.Key.SubDepartmentName,

                                                  Total = grp.Count(x => x.IsUnsafeAct) + grp.Count(x => x.IsUnsafeCondition)
                                                            + grp.Count(x => x.IsSafeAct) + grp.Count(x => x.IsWFH),
                                                  TotalUnsafeAct = grp.Count(x => x.IsUnsafeAct),
                                                  TotalUnsafeCondition = grp.Count(x => x.IsUnsafeCondition),
                                                  TotalSafeAct = grp.Count(x => x.IsSafeAct),
                                                  TotalWorkFromHome = grp.Count(x => x.IsWFH),
                                              });

                var totalCount = 0;
                IEnumerable<Guid> lstUserId = Enumerable.Empty<Guid>();

                #region Find List User base on Organization Hierachy
                var lstReportSubmitId = query.Where(x => x.Status != Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft)
                                                .Select(x => x.ReporterId)
                                                .ToList();

                var userQuery = unitOfWork.UserRepository.GetQuery(true)
                                   .Where(x => !lstReportSubmitId.Contains(x.Id));

                if (request.LocationId.HasValue)
                {
                    var lstEnterpriseId = userQuery.SelectMany(x => x.MDEnterpriseUserMappings.Select(u => u.MDEnterpriseId))
                                            .ToList();

                    var userMappings = unitOfWork.MDLocationRepository.GetQuery(true)
                                   .Where(x => lstEnterpriseId.Contains(x.MDEnterpriseId))
                                   .Select(x => new UAUCStatisticSearchEnterprise
                                   {
                                       LocationId = x.Id,
                                       MDEnterpriseId = x.MDEnterpriseId,
                                       ListUserId = x.MDEnterprise.MdEnterpriseUserMappings.Select(u => u.UserId),
                                   });

                    userMappings = this.ApplyFiterEnterprise(userMappings, request);

                    lstUserId = userMappings.SelectMany(x => x.ListUserId).Distinct();
                }
                else
                {
                    var users = userQuery
                               .Select(x => new UAUCStatisticSearchEnterprise
                               {
                                   UserId = x.Id,
                                   ListEnterpriseId = x.MDEnterpriseUserMappings.Select(e => e.MDEnterpriseId),
                               });
                    users = this.ApplyFiterEnterprise(users, request);

                    lstUserId = users.Select(x => x.UserId).Distinct();
                }

                var lstUserNotYetSubmit = userQuery.Where(x => lstUserId.Contains(x.Id))
                                     .Select(x => new OverallSubmissionDetailModel
                                     {
                                         Observer = x.DisplayName,
                                         ReporterId = x.Id,
                                         HasImage = x.ThumbnailPhoto != null,

                                         DepartmentName = string.Empty,
                                         OracleCompanyName = string.Empty,
                                         SubDepartmentName = string.Empty,

                                         Total = 0,
                                         TotalUnsafeAct = 0,
                                         TotalUnsafeCondition = 0,
                                         TotalSafeAct = 0,
                                         TotalWorkFromHome = 0,
                                     });
                #endregion

                var lstUserMerge = lstUserNotYetSubmit.Union(lstUserSubmitDraft);

                if (string.IsNullOrEmpty(request.OrderBy))
                {
                    lstUserMerge = lstUserMerge.OrderByDescending(o => o.Observer);
                }
                else
                {
                    lstUserMerge = lstUserMerge.OrderByExtensition(request.OrderBy, request.OrderDirection);
                }

                totalCount = lstUserMerge.Count();

                var results = await lstUserMerge
                               .Skip(request.PageNumber * request.PageSize)
                               .Take(request.PageSize)
                               .Select(x => new OverallSubmissionDetailViewModel
                               {
                                   ObserverReporter = new Petronas.Domain.ViewModel.ObserverViewModel()
                                   {
                                       UserId = x.ReporterId,
                                       Name = x.Observer,
                                       HasImage = x.HasImage,
                                   },
                                   Reporter = x.Observer,
                                   DepartmentName = x.DepartmentName,
                                   OracleCompanyName = x.OracleCompanyName,
                                   SubDepartmentName = x.SubDepartmentName,
                                   TotalUnsafeAct = x.TotalUnsafeAct,
                                   TotalUnsafeCondition = x.TotalUnsafeCondition,
                                   TotalSafeAct = x.TotalSafeAct,
                                   TotalWorkFromHome = x.TotalWorkFromHome,
                                   Total = x.Total
                               })
                               .ToListAsync();

                return new PaginatedResult<OverallSubmissionDetailViewModel>(
                  request.PageNumber,
                  request.PageSize,
                  totalCount,
                  results);
            }
        }
    }

    public class OverallSubmissionDetailModel
    {
        public string Observer { get; set; }
        public Guid ReporterId { get; set; }
        public bool HasImage { get; set; }

        public string DepartmentName { get; set; }
        public string OracleCompanyName { get; set; }
        public string SubDepartmentName { get; set; }

        public int Total { get; set; }
        public int TotalUnsafeAct { get; set; }
        public int TotalUnsafeCondition { get; set; }
        public int TotalSafeAct { get; set; }
        public int TotalWorkFromHome { get; set; }
    }

}