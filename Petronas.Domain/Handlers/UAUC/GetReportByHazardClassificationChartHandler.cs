using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using Petronas.Domain.ViewModel.UAUC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant.UAUC;

namespace Petronas.Domain.Handlers.UAUC
{
    public class GetReportByHazardClassificationChartHandler : BaseHandler, ICommandHandler<UAUCReportViewCommand, List<ReportingByHazardChartViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GetReportByHazardClassificationChartHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<List<ReportingByHazardChartViewModel>> ExecuteAsync(UAUCReportViewCommand request)
        {
            var opuId = _signInManager.ListSelectedOpuIds;

            var pageIndex = request.PageNumber;

            var query = unitOfWork.UAUCReportRepository
                .GetQuery()
                .Where(c => opuId.Contains(c.MDEnterpriseId)
                            && c.LocationId.HasValue
                            && (c.Status == WorkflowStatus.UAUCReportWorkflowStatus.Endorsed
                                || c.Status == WorkflowStatus.UAUCReportWorkflowStatus.Approved
                                || c.Status == WorkflowStatus.UAUCReportWorkflowStatus.Closed));

            // Filter
            // From Month
            if (request.FromMonth != 0)
            {
                query = query.Where(r => r.ObservationDateTime.Value.Month >= request.FromMonth);
            }

            // To Month
            if (request.ToMonth != 0)
            {
                query = query.Where(r => r.ObservationDateTime.Value.Month <= request.ToMonth);
            }

            // Year
            if (request.InYear != 0)
            {
                query = query.Where(r => r.ObservationDateTime.Value.Year == request.InYear);
            }

            // Get Reference Users
            var referenceUsers = unitOfWork.UserRepository.GetQuery();
            //.Where(x => x.Roles.Any(y => y.Role.Name.Equals(Constant.UserRole.UAUCEndorser) ||
            //                            y.Role.Name.Equals(Constant.UserRole.UAUCReporter))).ToList();

            // Observer Category
            if (request.ObserverCategoryId.HasValue)
            {
                var listIds = referenceUsers.Where(x => x.CredentialSourceId == request.ObserverCategoryId).Select(x => x.Id);
                if (request.ObserverCategoryId.Value == Guid.Empty)
                {
                    //query = query.Where(x => !x.IsSubmitOwnReport || listIds.Contains(x.InsertedById));
                    query = query.Where(x =>
                                        (x.TypeOfSubmission == SubmitReportType.SubmitOwnReport && x.InsertedBy.CredentialSource == null)
                                     || (x.TypeOfSubmission == SubmitReportType.SubmitOnBehalf && referenceUsers.Where(c => c.Id == x.ReporterId).Select(c => c.CredentialSource).FirstOrDefault() == null)
                                     || (x.TypeOfSubmission == SubmitReportType.SubmitOnBehalf && !x.IsSubmitOwnReport)
                    );
                }
                else
                {
                    query = query.Where(x => (x.IsSubmitOwnReport && listIds.Contains(x.InsertedById))
                                          || (x.IsSubmitOwnReport && x.ReporterId.HasValue && listIds.Contains(x.ReporterId.Value)));
                }
            }

            // Reporter
            if (!string.IsNullOrEmpty(request.Reporter))
            {
                var reporterIds = referenceUsers
                    .Where(x => x.DisplayName.ToLower().Contains(request.Reporter.ToLower()))
                    .Select(x => x.Id).ToList();
                query = query.Where(x => (x.IsSubmitOwnReport && reporterIds.Contains(x.InsertedById))
                                         || (!x.IsSubmitOwnReport && x.Reporter.Contains(request.Reporter)));
            }

            // Selected Locations
            if (request.LocationIds.Any())
            {
                query = query.Where(r => request.LocationIds.Contains(r.LocationId.Value));
            }

            var lstIdReport = query.Select(i => i.Id);

            //var checklists = unitOfWork.MDCheckListRepository
            //    .GetQuery()
            //    .Where(x => x.IsActive
            //    && x.ParentId == null
            //    )
            //    .OrderBy(x => x.Name)
            //    .Select(x => new
            //    {
            //        x.Id,
            //        x.Name,
            //        x.ParentId,
            //        x.Type
            //    });

            var checklistQuery = unitOfWork.MDCheckListRepository
                .GetQuery()
                .Where(x => x.IsActive
                && x.ParentId == null
                )
                .OrderBy(x => x.Name);



            // UnSafe Act Check list 
            var unsafeActParents = await UaucReportCheckListHelper
                .GetCheckListByEnterprise(unitOfWork, _signInManager, checklistQuery.Where(x => x.Type == HazardClassification.UnsafeAct),
                    opuId.FirstOrDefault(), false);
            var countUnsafeActStatus = CountChecklistStatus(unsafeActParents, lstIdReport, HazardClassification.UnsafeAct);
            //var unSafeActReportChecklist = reportChecklists.Where(x => x.IsUnsafeAct).ToList();
            //var unSafeActCountOpenChecklist = CountOpenChecklist(unsafeActParents.Select(x => x.Id).ToList(), unSafeActReportChecklist, lstChildCheckList);
            //var unSafeActCountClosedChecklist = CountClosedChecklist(unsafeActParents.Select(x => x.Id).ToList(), unSafeActReportChecklist, lstChildCheckList);
            //var unSafeActSum = unSafeActCountOpenChecklist.Sum() + unSafeActCountClosedChecklist.Sum();
            // Create unsafe act chart check list data
            var unsafeActData = new ReportingByHazardChartViewModel()
            {
                Hazard = HazardClassification.UnsafeAct,
                Total = countUnsafeActStatus.Item3,
                Labels = unsafeActParents.Select(x => x.Name).ToList(),
                Items = new List<ReportingByHazardChartChecklistStatusModel>()
                {
                    new ReportingByHazardChartChecklistStatusModel()
                    {
                        Name = "Open",
                        Color = "#0712eb",
                        Data = countUnsafeActStatus.Item1,
                    },
                    new ReportingByHazardChartChecklistStatusModel()
                    {
                        Name = "Closed",
                        Color = "#ff0000",
                        Data = countUnsafeActStatus.Item2,
                    },
                }
            };

            // unsafe condition
            var unsafeConditionParents = await UaucReportCheckListHelper
                .GetCheckListByEnterprise(unitOfWork, _signInManager, checklistQuery.Where(x => x.Type == HazardClassification.UnsafeCondition),
                    opuId.FirstOrDefault(), false);
            var countUnsafeConditionStatus = CountChecklistStatus(unsafeConditionParents, lstIdReport, HazardClassification.UnsafeCondition);
            //var unSafeConditionReportChecklist = reportChecklists.Where(x => x.IsUnsafeCondition).ToList();
            //var unSafeConditionCountOpenChecklist = CountOpenChecklist(unsafeConditionParents.Select(x => x.Id).ToList(), unSafeConditionReportChecklist, lstChildCheckList);
            //var unSafeConditionCountClosedChecklist = CountClosedChecklist(unsafeConditionParents.Select(x => x.Id).ToList(), unSafeConditionReportChecklist, lstChildCheckList);
            //var unSafeConditionSum = unSafeConditionCountOpenChecklist.Sum() + unSafeConditionCountClosedChecklist.Sum();
            // Create unsafe condition chart check list data
            var unsafeConditionData = new ReportingByHazardChartViewModel()
            {
                Hazard = HazardClassification.UnsafeCondition,
                Total = countUnsafeConditionStatus.Item3,
                Labels = unsafeConditionParents.Select(x => x.Name).ToList(),
                Items = new List<ReportingByHazardChartChecklistStatusModel>()
                {
                    new ReportingByHazardChartChecklistStatusModel()
                    {
                        Name = "Open",
                        Color = "#0712eb",
                        Data = countUnsafeConditionStatus.Item1,
                    },
                    new ReportingByHazardChartChecklistStatusModel()
                    {
                        Name = "Closed",
                        Color = "#ff0000",
                        Data = countUnsafeConditionStatus.Item2,
                    },
                }
            };

            // Get safe act check list
            var safeActParents = await UaucReportCheckListHelper
                .GetCheckListByEnterprise(unitOfWork, _signInManager, checklistQuery.Where(x => x.Type == HazardClassification.SafeAct),
                    opuId.FirstOrDefault(), false);
            var countSafeActStatus = CountChecklistStatus(safeActParents, lstIdReport, HazardClassification.SafeAct);
            //var safeActReportChecklist = reportChecklists.Where(x => x.IsSafeAct).ToList();
            //var safeActCountOpenChecklist = CountOpenChecklist(safeActParents.Select(x => x.Id).ToList(), safeActReportChecklist, lstChildCheckList);
            //var safeActCountClosedChecklist = CountClosedChecklist(safeActParents.Select(x => x.Id).ToList(), safeActReportChecklist, lstChildCheckList);
            //var safeActSum = safeActCountClosedChecklist.Sum() + safeActCountOpenChecklist.Sum();
            // Create safe act chart check list data  | reportChecklists.Where(x => x.IsSafeAct).Count()
            var safeActData = new ReportingByHazardChartViewModel()
            {
                Hazard = HazardClassification.SafeAct,
                Total = countSafeActStatus.Item3,
                Labels = safeActParents.Select(x => x.Name).ToList(),
                Items = new List<ReportingByHazardChartChecklistStatusModel>()
                {
                    new ReportingByHazardChartChecklistStatusModel()
                    {
                        Name = "Open",
                        Color = "#0712eb",
                        Data = countSafeActStatus.Item1,
                    },
                    new ReportingByHazardChartChecklistStatusModel()
                    {
                        Name = "Closed",
                        Color = "#ff0000",
                        Data = countSafeActStatus.Item2,
                    },
                }
            };

            // List result data for chart
            var resultData = new List<ReportingByHazardChartViewModel>()
            {
                unsafeActData,
                unsafeConditionData,
                safeActData,
            };

            return resultData;
        }

        #region unused
        /// <summary>
        /// Count all check list with status endorsed or pending endorsement
        /// </summary>
        /// <param name="parentIds"></param>
        /// <param name="reportChecklists"></param>
        /// <param name="lstChildCheckList"></param>
        /// <returns></returns>
        //private List<int> CountOpenChecklist(List<Guid> parentIds, List<dynamic> reportChecklists, List<dynamic> lstChildCheckList)
        //{
        //    var countOpenStatusData = new List<int>();
        //    foreach (var parentId in parentIds)
        //    {
        //        var childChecklists = lstChildCheckList.Where(x => x.ParentId == parentId)
        //            .Select(x => x.Id).ToList();


        //        var countOpenStatus = reportChecklists.Where(y => childChecklists.Contains(y.ChecklistId)
        //                                                && (y.Status.Equals(UAUCReportStatus.Endorsed) ||
        //                                                    y.Status.Equals(UAUCReportStatus.PendingEndorsement))).Count();

        //        countOpenStatusData.Add(countOpenStatus);
        //    }
        //    return countOpenStatusData;
        //}

        /// <summary>
        /// Count all check list with status closed
        /// </summary>
        /// <param name="parentIds"></param>
        /// <param name="reportChecklists"></param>
        /// <returns></returns>
        //private List<int> CountClosedChecklist(List<Guid> parentIds, List<dynamic> reportChecklists, List<dynamic> lstChildCheckList)
        //{
        //    var countClosedStatusData = new List<int>();
        //    foreach (var parentId in parentIds)
        //    {
        //        var childChecklists = lstChildCheckList.Where(x => x.ParentId == parentId)
        //            .Select(x => x.Id).ToList();
        //        var temp = reportChecklists.Where(y => childChecklists.Contains(y.ChecklistId)).ToList();
        //        var countClosedStatus = reportChecklists
        //                            .Where(x => childChecklists.Contains(x.ChecklistId)
        //                                && x.Status == UAUCReportStatus.Closed).Count();

        //        countClosedStatusData.Add(countClosedStatus);
        //    }
        //    return countClosedStatusData;
        //}
        #endregion
        #region Count Checklist Status
        private Tuple<List<int>, List<int>, int> CountChecklistStatus(List<CheckListViewModel> checklistParents, IQueryable<Guid> lstIdReport, string hazardType)
        {
            var parentIds = checklistParents.Select(x => x.Id);
            var reportChecklists = unitOfWork.UAUCReportChecklistRepository.GetQuery().Where(i => lstIdReport.Contains(i.UAUCReportId) && !i.UAUCReport.IsDeleted)
                                        .Select(t => new
                                        {
                                            t.ChecklistId,
                                            t.UAUCReport.IsUnsafeAct,
                                            t.UAUCReport.IsUnsafeCondition,
                                            t.UAUCReport.IsSafeAct,
                                            t.UAUCReport.Status,
                                        }); ;
            if (hazardType == HazardClassification.UnsafeAct)
            {
                reportChecklists = reportChecklists.Where(x => x.IsUnsafeAct);
            }
            if (hazardType == HazardClassification.UnsafeCondition)
            {
                reportChecklists = reportChecklists.Where(x => x.IsUnsafeCondition);
            }
            if (hazardType == HazardClassification.SafeAct)
            {
                reportChecklists = reportChecklists.Where(x => x.IsSafeAct);
            }

            var lstChildCheckList = unitOfWork.MDCheckListRepository.GetQuery()
                .Where(t => t.ParentId.HasValue).Select(t => new
                {
                    t.Id,
                    t.ParentId,
                });

            // Count Open Status
            var countOpenStatusData = new List<int>();
            foreach (var parentId in parentIds)
            {
                var childChecklists = lstChildCheckList.Where(x => x.ParentId == parentId)
                    .Select(x => x.Id);


                var countOpenStatus = reportChecklists.Where(y => childChecklists.Contains(y.ChecklistId)
                                                        && (y.Status.Equals(WorkflowStatus.UAUCReportWorkflowStatus.Endorsed) ||
                                                            y.Status.Equals(WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement) ||
                                                            y.Status.Equals(WorkflowStatus.UAUCReportWorkflowStatus.Approved) ||
                                                            y.Status.Equals(WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval))).Count();

                countOpenStatusData.Add(countOpenStatus);
            }

            // Count Closed Status
            var countClosedStatusData = new List<int>();
            foreach (var parentId in parentIds)
            {
                var childChecklists = lstChildCheckList.Where(x => x.ParentId == parentId)
                    .Select(x => x.Id);

                var countClosedStatus = reportChecklists
                                    .Where(x => childChecklists.Contains(x.ChecklistId)
                                        && x.Status == WorkflowStatus.UAUCReportWorkflowStatus.Closed).Count();

                countClosedStatusData.Add(countClosedStatus);
            }

            var sum = countOpenStatusData.Sum() + countClosedStatusData.Sum();

            return new Tuple<List<int>, List<int>, int>(countOpenStatusData, countClosedStatusData, sum);
        }
        #endregion
    }
}
