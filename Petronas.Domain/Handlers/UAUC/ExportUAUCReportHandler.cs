using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Helpers.CustomAttributes;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.UAUC;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class ExportUaucReportHandler : BaseHandler, ICommandHandler<UAUCReportSearchCommand, ExportUaucReportStreamViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        public ExportUaucReportHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<ExportUaucReportStreamViewModel> ExecuteAsync(UAUCReportSearchCommand request)
        {
            #region 1. Query filter Report
            var timer1 = new Stopwatch();
            timer1.Start();
            var searchEnterprisePDT = CommonHelper.GetAppSettingBooleanValue(Constant.Configuration.SearchEnterprisePDT);

            var opuIds = _signInManager.ListSelectedOpuIds;
            var currentOpuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
            if ((opuIds.Contains(new Guid("546c7998-0d38-4181-8460-dc9600fc8e7f"))
               || opuIds.Contains(new Guid("5f34049c-a276-4fe8-9cf0-0ce3dd91a2c4")))
               && !opuIds.Contains(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480")))
                opuIds.Add(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480"));

            var query = await ApplyFilter(request);

            var joinedQuery = query.Select(q => new ExportUaucReportFilterModel()
            {
                Id = q.Id,
                ReportNo = q.ReportNo,
                Observation = q.Observation,
                HazardClassification = q.HazardClassification,
                Reporter = q.ReporterId != null ? q.ReporterUser.DisplayName : q.Reporter,
                EmailReporter = q.ReporterId != null ? q.ReporterUser.Email : string.Empty,
                IsSafeAct = q.IsSafeAct,
                IsUnsafeCondition = q.IsUnsafeCondition,
                IsUnsafeAct = q.IsUnsafeAct,
                IsWFH = q.IsWFH,
                IsStaff = q.IsStaff,
                ExactLocation = q.ExactLocation,
                Department = q.Department,
                SponsoringDepartmentId = q.SponsoringDepartmentId,
                SponsoringDepartment = q.SponsoringDepartment.Name,
                CompanyOid = q.CompanyOid,
                OracleCompanyName = q.OracleCompanyName,
                ActivityPerformedBy = q.ActivityPerformedBy,
                Activity = q.ActivityNames,
                ObservationDateTime = q.ObservationDateTime,
                SubmittedDate = q.SubmittedDate,
                Status = q.Status,
                IsProcessSafety = q.IsProcessSafety,
                LocationId = q.LocationId,
                LocationName = q.Location.Name,
                HazardDescription = q.HazardDescription,
                CorrectionImmediateAction = q.CorrectionImmediateAction,
                EndorserUserName = q.EndorserUser.DisplayName,
                EndorserUserId = q.EndorserUserId,
                StopWork = q.StopWork,
                ActionTaken = q.IsUnsafeAct || q.IsUnsafeCondition ? null : q.ActionTaken,
                TypeOfSubmission = q.TypeOfSubmission,
                Checklist = q.Checklist,
                OtherObservers = q.UAUCReportOtherObservers.OrderBy(oo => oo.InsertedAt)
                    .Select(oo => new OtherObserverInfoModel()
                    {
                        DisplayName = oo.DisplayName,
                        IsRegisterUser = oo.IsRegisterUser,
                        Email = oo.User.Email
                    }),

                InsertedAt = q.InsertedAt,
                ClosureRemark = q.ClosureRemark,
                SubDepartmentId = q.SubDepartmentId,
                SubDepartment = q.SubDepartment.Name,
                ParentChecklistNames = q.ParentChecklistNames,
                Company = q.Company,
                MdEnterpriseId = q.MDEnterpriseId,
                LocationPdtId = q.LocationPdtId,
                IsResolveMySelf = q.IsResolveMySelf,
                IsGeneratedByPublicForm = q.IsGeneratedByPublicForm,
                IsFromMobile = q.IsFromMobile,
                ObserverEmail = q.ObserverEmail
            });

            //filter
            if (!string.IsNullOrEmpty(request.Reporter))
            {
                joinedQuery = joinedQuery.Where(c => c.Reporter.Contains(request.Reporter)
                    || c.OtherObservers.Any(oo => oo.DisplayName.Contains(request.Reporter)));
            }

            if (!string.IsNullOrEmpty(request.uaucReference))
                joinedQuery = joinedQuery.Where(c => c.ReportNo.Contains(request.uaucReference));

            if (!string.IsNullOrEmpty(request.CorrectionImmediateAction))
                joinedQuery = joinedQuery.Where(c => c.CorrectionImmediateAction.Contains(request.CorrectionImmediateAction));

            if (!string.IsNullOrEmpty(request.Observation))
                joinedQuery = joinedQuery.Where(c => c.Observation.Contains(request.Observation));

            var lstOpenStatus = new List<string>
                    {
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft,
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Reverted,
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement,
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Endorsed,
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval,
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Approved
                    };

            if (!request.EndorserOnly.HasValue && !string.IsNullOrEmpty(request.ReportStatus))
            {
                if (request.ReportStatus.Equals(Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Open))
                {
                    joinedQuery = joinedQuery.Where(c => lstOpenStatus.Contains(c.Status));
                }
                else if (request.ReportStatus ==
                         Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingActionItemAssignment)
                {
                    var actionItemQuery = unitOfWork.ActionItemRepository.GetQuery();
                    joinedQuery = joinedQuery.Where(t =>
                        t.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Approved ||
                        t.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Endorsed);
                    joinedQuery = from u in joinedQuery
                                  from a in actionItemQuery.Where(a => a.UAUCReportId == u.Id).DefaultIfEmpty()
                                  where a == null
                                  select u;
                }
                else
                    joinedQuery = joinedQuery.Where(c => c.Status.Equals(request.ReportStatus));
            }

            if (request.ListStatus != null && request.ListStatus.Any())
            {
                if (request.ListStatus.Contains(Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Open))
                {
                    request.ListStatus.AddRange(lstOpenStatus);
                    request.ListStatus = request.ListStatus.Distinct().ToList();
                }
                joinedQuery = joinedQuery.Where(c => request.ListStatus.Contains(c.Status));
            }

            if (request.EndorserOnly != null)
            {
                joinedQuery = joinedQuery.Where(c => c.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement
                    || c.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Endorsed
                    || c.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingForApproval
                    || c.Status == Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Approved);
                joinedQuery = joinedQuery.Where(c => c.EndorserUserId == request.EndorserUserId);
            }

            if (!string.IsNullOrEmpty(request.HazardClassificationId))
            {
                if (request.HazardClassificationId.Equals(Constant.UAUC.HazardClassification.SafeObservation))
                    request.HazardClassificationId = Constant.UAUC.HazardClassification.SafeAct;

                switch (request.HazardClassificationId)
                {
                    case Constant.UAUC.HazardClassification.SafeAct:
                        joinedQuery = joinedQuery.Where(c => c.IsSafeAct);
                        break;
                    case Constant.UAUC.HazardClassification.UnsafeAct:
                        joinedQuery = joinedQuery.Where(c => c.IsUnsafeAct);
                        break;
                    case Constant.UAUC.HazardClassification.WorkFromHome:
                        joinedQuery = joinedQuery.Where(c => c.IsWFH);
                        break;
                    case Constant.UAUC.HazardClassification.UnsafeCondition:
                        joinedQuery = joinedQuery.Where(c => c.IsUnsafeCondition);
                        break;
                }
            }

            var requestDepartmentName = string.Empty;
            if (request.SponsoringDepartmentId.Any())
            {
                joinedQuery = joinedQuery.Where(c => request.SponsoringDepartmentId.Contains(c.SponsoringDepartmentId.Value));

                var departmentNames = await unitOfWork.MDLocationRepository.GetQuery(d => request.SponsoringDepartmentId.Contains(d.Id))
                    .Select(d => d.Name)
                    .ToListAsync();
                requestDepartmentName = string.Join(Environment.NewLine, departmentNames);
            }

            if (request.CompanyOids.Any())
                joinedQuery = joinedQuery.Where(c => request.CompanyOids.Contains(c.CompanyOid));

            if (request.DepartmentId != null)
            {
                requestDepartmentName = await unitOfWork.MDLocationRepository.GetQueryById(request.DepartmentId.Value)
                    .Select(d => d.Name)
                    .FirstOrDefaultAsync();
                if (!string.IsNullOrEmpty(requestDepartmentName))
                    joinedQuery = joinedQuery.Where(c => c.Department == requestDepartmentName);
            }

            if (request.ProcessSafety.HasValue)
                joinedQuery = joinedQuery.Where(c => c.IsProcessSafety == request.ProcessSafety);

            switch (request.ReporterType)
            {
                case Constant.UAUCInsight.ReporterType.Staff:
                    joinedQuery = joinedQuery.Where(d => d.IsStaff);
                    break;
                case Constant.UAUCInsight.ReporterType.Contractor:
                    joinedQuery = joinedQuery.Where(d => !d.IsStaff);
                    break;
            }

            if (request.StopWork.HasValue)
                joinedQuery = joinedQuery.Where(c => c.StopWork == request.StopWork);

            if (request.LocationIds != null && request.LocationIds.Any())
                joinedQuery = joinedQuery.Where(c => request.LocationIds.Contains(c.LocationId.Value) || request.LocationIds.Contains(c.LocationPdtId.Value));

            if (request.FromDate.HasValue)
                joinedQuery = joinedQuery.Where(x => x.ObservationDateTime >= request.FromDate.Value);

            if (request.ToDate.HasValue)
            {
                request.ToDate = DateTimeHelper.CombineDateAndTimeToDateTime(request.ToDate.Value.ToString("MM/dd/yyyy"), Constant.TimeEndDate);
                joinedQuery = joinedQuery.Where(x => x.ObservationDateTime <= request.ToDate.Value);
            }

            if (request.ReportLogDate.HasValue)
            {
                var logDate = request.ReportLogDate.Value.ToShortDateString();
                var listReportIds = await unitOfWork.WorkflowHistoryRepository.GetQuery(x => x.UpdatedAt.ToShortDateString() == logDate)
                    .Select(r => r.RecordId)
                    .Distinct()
                    .ToListAsync();
                joinedQuery = joinedQuery.Where(x => listReportIds.Contains(x.Id));
            }

            if (request.SubDepartmentIds != null && request.SubDepartmentIds.Any())
            {
                joinedQuery = joinedQuery.Where(x => request.SubDepartmentIds.Contains(x.SubDepartmentId.Value));
            }

            if (request.ActionItemStatuses != null && request.ActionItemStatuses.Any())
            {
                var actionItemQuery =
                    unitOfWork.ActionItemRepository.GetQuery(t => request.ActionItemStatuses.Contains(t.Status)).Select(t => t.UAUCReportId);

                joinedQuery = joinedQuery.Join(actionItemQuery, u => u.Id, a => a, (u, a) => u);
            }

            if (request.IsResolveMySelf.HasValue)
            {
                joinedQuery = joinedQuery.Where(c => c.IsResolveMySelf == request.IsResolveMySelf.Value);
            }

            switch (request.ReportChannel)
            {
                case Constant.UAUC.ReportChannel.Web:
                    joinedQuery = joinedQuery.Where(x => (!x.IsGeneratedByPublicForm.HasValue || !x.IsGeneratedByPublicForm.Value)
                                                         && (!x.IsFromMobile.HasValue || !x.IsFromMobile.Value));
                    break;
                case Constant.UAUC.ReportChannel.MobileApp:
                    joinedQuery = joinedQuery.Where(x => x.IsFromMobile.HasValue && x.IsFromMobile.Value);
                    break;
                case Constant.UAUC.ReportChannel.PublicForm:
                    joinedQuery = joinedQuery.Where(x => x.IsGeneratedByPublicForm.HasValue && x.IsGeneratedByPublicForm.Value);
                    break;
            }

            //Order
            if (string.IsNullOrEmpty(request.OrderBy))
                joinedQuery = joinedQuery.OrderByDescending(o => o.InsertedAt);
            else
                joinedQuery = joinedQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);

            var listReports = await joinedQuery.Take(request.LimitReport).ToListAsync();
            timer1.Stop();
            #endregion

            #region 2. Update additions info
            var timer2 = new Stopwatch();
            timer2.Start();
            await this.MapParentLocationNameAsync(opuIds, listReports);
            this.MapActivity(listReports);
            this.MapChecklist(listReports);
            await MapActionItem(listReports);
            timer2.Stop();
            #endregion

            #region 3. Export to Excel file stream - by CloseXml
            var timer3 = new Stopwatch();
            timer3.Start();

            var requestLocationNames = new List<string>();
            var requestLocationPdtNames = new List<string>();
            if (request.LocationIds.Any() || request.LocationPdtIds.Any())
            {
                var tempRequestLocationNames = await unitOfWork.MDLocationRepository.GetQuery(l => request.LocationIds.Contains(l.Id))
                    .Select(l => new
                    {
                        LocationId = l.Id,
                        l.Name
                    })
                    .ToListAsync();

                requestLocationNames = tempRequestLocationNames.Where(d => request.LocationIds.Contains(d.LocationId)).Select(d => d.Name).ToList();
                requestLocationPdtNames = tempRequestLocationNames.Where(d => request.LocationPdtIds.Contains(d.LocationId)).Select(d => d.Name).ToList();
            }

            var searchCriteriaDt = new DataTable("Search Criteria");
            searchCriteriaDt.Columns.Add("Search Field");
            searchCriteriaDt.Columns.Add("Search Value");

            // Left Condition
            var stringLocationNames = string.Empty;

            foreach (var item in requestLocationNames)
            {
                var temp = string.Empty;

                if (stringLocationNames.Length >= 32667)
                {
                    searchCriteriaDt.Rows.Add("Location", stringLocationNames);
                    stringLocationNames = string.Empty;
                }

                temp = string.IsNullOrEmpty(stringLocationNames) ? item : string.Concat(",\n", item);

                stringLocationNames += temp;
            }

            searchCriteriaDt.Rows.Add("Location", stringLocationNames);
            searchCriteriaDt.Rows.Add("Observation Type", request.HazardClassificationId);
            searchCriteriaDt.Rows.Add("Process Safety", request.ProcessSafety != null ? (request.ProcessSafety.Value ? "Yes" : "No") : string.Empty);
            searchCriteriaDt.Rows.Add("UAUC Reporter", request.ReporterType);
            searchCriteriaDt.Rows.Add("From Date", request.FromDate.HasValue ? request.FromDate.Value.ToString("dd MMM yyyy") : string.Empty);
            searchCriteriaDt.Rows.Add("To Date", request.ToDate.HasValue ? request.ToDate.Value.ToString("dd MMM yyyy") : string.Empty);

            searchCriteriaDt.Rows.Add("", "");

            // Right Condition
            searchCriteriaDt.Rows.Add("Reporter/Observer Name", request.Reporter);
            searchCriteriaDt.Rows.Add("UAUC Reference No.", request.ReportNo);
            searchCriteriaDt.Rows.Add("Observation", request.Observation);
            searchCriteriaDt.Rows.Add("Report Status", request.ReportStatus);
            var oracleCompanyNames = new List<string>();
            if (request.CompanyOids.Any())
                oracleCompanyNames = await unitOfWork.OracleCompanyRepository.GetQuery(d => request.CompanyOids.Contains(d.Oid)).OrderBy(d => d.Name).Select(d => d.Name).ToListAsync();
            searchCriteriaDt.Rows.Add("Company", string.Join(Environment.NewLine, oracleCompanyNames));
            searchCriteriaDt.Rows.Add("Department", requestDepartmentName);
            searchCriteriaDt.Rows.Add("Stop Work", request.StopWork != null ? (request.StopWork.Value ? "Yes" : "No") : string.Empty);

            var stringLocationPdfNames = string.Empty;

            foreach (var item in requestLocationPdtNames)
            {
                var temp = string.Empty;

                if (stringLocationPdfNames.Length >= 32667)
                {
                    searchCriteriaDt.Rows.Add("OPU-Parent", stringLocationPdfNames);
                    stringLocationPdfNames = string.Empty;
                }

                temp = string.IsNullOrEmpty(stringLocationPdfNames) ? item : string.Concat(",\n", item);

                stringLocationPdfNames += temp;
            }
            searchCriteriaDt.Rows.Add("OPU-Parent", stringLocationPdfNames);
            if (!request.EndorserOnly.HasValue)
            {
                searchCriteriaDt.Rows.Add("Resolved myself", request.IsResolveMySelf.HasValue ? (request.IsResolveMySelf.Value ? "Yes" : "No") : string.Empty);
                searchCriteriaDt.Rows.Add("Reporting Channel", request.ReportChannel);
            }

            var listExcelModel = listReports.Select(d => new ExportUaucReportModel()
            {
                Id = d.Id,
                ReportNo = d.ReportNo,
                TypeOfSubmission = d.TypeOfSubmission,
                Observation = d.Observation,
                HazardClassification = d.HazardClassification,
                HazardDescription = d.HazardDescription,
                StopWork = d.StopWork,
                Reporter = d.Reporter,
                EmailReporter = string.IsNullOrEmpty(d.EmailReporter) 
                                    ? d.IsGeneratedByPublicForm.HasValue && d.IsGeneratedByPublicForm.Value ? d.ObserverEmail :string.Empty 
                                    : d.EmailReporter,
                Department = d.Department,
                OracleCompanyName = d.OracleCompanyName,
                SponsoringDepartment = d.SponsoringDepartment,
                ResolveMyself = d.IsResolveMySelf.HasValue ? d.IsResolveMySelf.Value ? "Yes" : "No" : string.Empty,
                CorrectionImmediateAction = d.CorrectionImmediateAction,
                ActionTaken = d.ActionTaken,
                ActivityPerformedBy = d.ActivityPerformedBy,
                Activity = d.Activity,
                ObservationDateTime = d.ObservationDateTime,
                SubmittedDate = d.SubmittedDate,
                ParentLocation = d.ParentLocation,
                LocationName = d.LocationName,
                ExactLocation = d.ExactLocation,
                Status = d.Status,
                EndorserUserName = d.EndorserUserName,
                OtherObservers = d.OtherObservers,
                Checklists = d.Checklists,
                SubDepartment = d.SubDepartment,
                ActionItemId = d.ActionItemId,
                ActionItemDescription = d.ActionItemDescription,
                ActionItemDueDate = d.ActionItemDueDate,
                ActionItemParty = d.ActionItemParty,
                ActionItemStatus = d.ActionItemStatus,
                ActionItemVerifier = d.ActionItemVerifier,
                ParentChecklists = d.ParentChecklists,
                ClosureRemark = d.ClosureRemark,
                Company = d.Company,
                ActionItemPriority = d.ActionItemPriority,
                ReportingChannel = UaucFunctionHelper.GetReportChannel(d.IsGeneratedByPublicForm, d.IsFromMobile)
            })
            .ToList();

            var reportByRefNoDt = CommonHelper.ConvertListToDataTableWithPosition(listExcelModel, typeof(ExcelHeaderAttribute));
            if (request.EndorserOnly.HasValue && request.EndorserOnly.Value)
            {
                reportByRefNoDt.Columns.Remove("Resolved myself");
                reportByRefNoDt.Columns.Remove("Reporting Channel");
            }
            
            reportByRefNoDt.TableName = "Report by Reference No.";

            var lstOpuIds = _signInManager.ListSelectedOpuIds;
            var lstChecklists = await unitOfWork.MDCheckListRepository.GetQuery(t => lstOpuIds.Contains(t.NewMdEnterpriseId))
                .Select(t => new { t.Name, t.ParentId, t.Id }).ToListAsync();

            var reportByChecklistDt = new DataTable("Segregated by Checklist");
            DataColumn checklistCol = null;
            DataColumn parentChecklistCol = null;
            foreach (DataColumn col in reportByRefNoDt.Columns)
            {
                if (col.ColumnName == "Classification Sub-Checklist")
                    checklistCol = reportByChecklistDt.Columns.Add(col.ColumnName, col.DataType);
                else if (col.ColumnName == "Classification Checklist")
                    parentChecklistCol = reportByChecklistDt.Columns.Add(col.ColumnName, col.DataType);
                else
                    reportByChecklistDt.Columns.Add(col.ColumnName, col.DataType);
            }
            for (int i = 0; i < listExcelModel.Count; i++)
            {
                var excelModel = listExcelModel[i];
                if (excelModel.Checklists == null || excelModel.Checklists.Count == 0 || excelModel.Checklists.Count == 1)
                {
                    var values = reportByRefNoDt.Rows[i].ItemArray;
                    var newRow = reportByChecklistDt.Rows.Add(values);
                }
                else
                {
                    foreach (var checklist in excelModel.Checklists)
                    {
                        var values = reportByRefNoDt.Rows[i].ItemArray;
                        var newRow = reportByChecklistDt.Rows.Add(values);
                        newRow[checklistCol] = checklist;
                        var parentId = lstChecklists.Where(t => t.Name == checklist).Select(t => t.ParentId).FirstOrDefault();
                        if (parentId.HasValue)
                        {
                            newRow[parentChecklistCol] = lstChecklists.Where(t => t.Id == parentId.Value).Select(t => t.Name).FirstOrDefault();
                        }
                    }
                }
            }

            reportByChecklistDt.Columns.Remove("Action Item Id");
            reportByChecklistDt.Columns.Remove("Action Item Description");
            reportByChecklistDt.Columns.Remove("Action Item Status");
            reportByChecklistDt.Columns.Remove("Action Item Due Date");
            reportByChecklistDt.Columns.Remove("Action Party");
            reportByChecklistDt.Columns.Remove("Action Verifier");
            reportByChecklistDt.Columns.Remove("Action Item Priority");

            var result = new ExportUaucReportStreamViewModel();
            result.FileName = $"UAUC_Report_{DateTime.Today.ToString("dd MMM yyyy")}.xlsx";
            result.FileStream = new MemoryStream();
            using (var excelWorkbook = new XLWorkbook())
            {
                excelWorkbook.Worksheets.Add(searchCriteriaDt, searchCriteriaDt.TableName);
                excelWorkbook.Worksheets.Add(reportByRefNoDt, reportByRefNoDt.TableName);
                excelWorkbook.Worksheets.Add(reportByChecklistDt, reportByChecklistDt.TableName);

                excelWorkbook.SaveAs(result.FileStream);
                result.FileStream.Position = 0;
            }
            timer3.Stop();
            #endregion

            Console.WriteLine($"timer1.Elapsed.TotalSeconds = {timer1.Elapsed.TotalSeconds}");
            Console.WriteLine($"timer2.Elapsed.TotalSeconds = {timer2.Elapsed.TotalSeconds}");
            Console.WriteLine($"timer3.Elapsed.TotalSeconds = {timer3.Elapsed.TotalSeconds}");

            return result;
        }

        private async Task<IQueryable<UAUCReport>> ApplyFilter(UAUCReportSearchCommand request)
        {
            var enterpriseId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var query = unitOfWork.UAUCReportRepository.GetQueryAsNoTracking();
            query = query.Where(t => !string.IsNullOrEmpty(t.Status) && t.ObservationDateTime.HasValue && t.Location.IsHideForUAUC != true);

            var type = unitOfWork.MDEnterpriseRepository.GetQuery(t => t.Id == enterpriseId).Select(t => t.EnterpriseType.Name).FirstOrDefault();
            if (type == Constant.EnterpriseType.BusinessUnit)
            {
                query = query.Where(t => t.BuId == enterpriseId || t.BuPdtId == enterpriseId);
            }
            else if (type == Constant.EnterpriseType.SubBusinessUnit)
            {
                var opuIds = EnterpriseHelper.GetListEnterpriseIdByEnterpriseIdParent(unitOfWork, enterpriseId);

                if ((opuIds.Contains(new Guid("546c7998-0d38-4181-8460-dc9600fc8e7f"))
                || opuIds.Contains(new Guid("5f34049c-a276-4fe8-9cf0-0ce3dd91a2c4")))
                && !opuIds.Contains(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480")))
                {
                    opuIds.Add(new Guid("d435e517-bdd7-4e3e-9db6-783fd008f480"));
                }

                query = query.Where(t => opuIds.Contains(t.MDEnterpriseId) || opuIds.Contains(t.MDEnterprisePdtId.Value));
            }
            else if (type == Constant.EnterpriseType.OPU)
            {
                query = query.Where(t => t.MDEnterpriseId == enterpriseId || t.MDEnterprisePdtId == enterpriseId);
            }
            return query;
        }

        private void MapChecklist(List<ExportUaucReportFilterModel> listReports)
        {
            //var timerMapChecklist = new Stopwatch();
            //timerMapChecklist.Start();
            foreach (var report in listReports)
            {
                if (!string.IsNullOrEmpty(report.Checklist))
                    report.Checklists = report.Checklist.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                if (!string.IsNullOrEmpty(report.ParentChecklistNames))
                    report.ParentChecklists = report.ParentChecklistNames.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries).ToList();
            }
            //timerMapChecklist.Stop();
            //Console.WriteLine($"timerMapChecklist.Elapsed.TotalSeconds = {timerMapChecklist.Elapsed.TotalSeconds}");
        }

        private async Task MapActionItem(List<ExportUaucReportFilterModel> listReports)
        {
            var lstOpuIds = listReports.Select(x => x.MdEnterpriseId).Distinct().ToList();
            var actionItemQuery = unitOfWork.ActionItemRepository.GetQuery(t => lstOpuIds.Contains(t.MDEnterpriseId));
            var priorities = unitOfWork.PriorityRepository.GetQuery().Select(t => new { t.Id, t.Name }).ToList();

            var lstActionItems = await actionItemQuery.Select(t => new
            {
                t.ActionDescription,
                t.ActionPartyId,
                t.ActionVerifierId,
                t.RunningNumber,
                t.UAUCReport.ReportNo,
                t.DueDate,
                t.Status,
                t.UAUCReportId,
                t.PriorityId
            }).ToListAsync();

            if (lstActionItems.Any())
            {
                var lstUserIds = lstActionItems.Select(t => t.ActionPartyId)
                    .Concat(lstActionItems.Select(t => t.ActionVerifierId)).Where(t => t.HasValue).Distinct();

                var userNames = await unitOfWork.UserRepository.GetQuery(t => lstUserIds.Contains(t.Id)).Select(t => new
                {
                    t.Id,
                    t.DisplayName
                }).ToListAsync();

                var lstUaucIds = lstActionItems.Select(t => t.UAUCReportId).ToList();

                var lstFilteredReport = listReports.Where(t => lstUaucIds.Contains(t.Id)).ToList();

                foreach (var report in lstFilteredReport)
                {
                    var lstActionItemByReport = lstActionItems.Where(t => t.UAUCReportId == report.Id).ToList();
                    if (lstActionItemByReport.Any())
                    {
                        report.ActionItemId = string.Join(";" + Environment.NewLine,
                            lstActionItemByReport.Select(t =>
                                string.Format(Constant.UAUC.ReferenceNoFormat.ActionItemNo, t.ReportNo,
                                    t.RunningNumber)));
                        report.ActionItemDescription = string.Join(";" + Environment.NewLine,
                            lstActionItemByReport.Select(t => t.ActionDescription));
                        report.ActionItemStatus = string.Join(";" + Environment.NewLine,
                            lstActionItemByReport.Select(t => t.Status));
                        report.ActionItemDueDate = string.Join(";" + Environment.NewLine,
                            lstActionItemByReport.Select(t => t.DueDate.ToString(Constant.DateFormatExcel)));
                        var lstActionPartyIds = lstActionItemByReport.Where(t => t.ActionPartyId.HasValue)
                            .Select(t => t.ActionPartyId.Value);
                        var lstActionPartyNames = userNames.Where(u => lstActionPartyIds.Contains(u.Id))
                            .Select(u => u.DisplayName);
                        report.ActionItemParty = string.Join(";" + Environment.NewLine,
                            lstActionPartyNames);
                        var lstActionVerifierIds = lstActionItemByReport.Where(t => t.ActionVerifierId.HasValue)
                            .Select(t => t.ActionVerifierId.Value);
                        var lstActionVerifierNames = userNames.Where(u => lstActionVerifierIds.Contains(u.Id))
                            .Select(u => u.DisplayName);
                        report.ActionItemVerifier = string.Join(";" + Environment.NewLine,
                            lstActionVerifierNames);
                        var lstPriorityIds = lstActionItemByReport.Select(t => t.PriorityId).ToList();

                        report.ActionItemPriority = string.Join(";" + Environment.NewLine,
                            lstPriorityIds.Select(t => priorities.Where(p => p.Id == t).Select(p => p.Name).FirstOrDefault()));
                    }
                }
            }
            //Console.WriteLine($"timerMapLocation.Elapsed.TotalSeconds = {timerMapLocation.Elapsed.TotalSeconds}");
        }

        private async Task MapParentLocationNameAsync(List<Guid> opuIds, List<ExportUaucReportFilterModel> listReports)
        {
            var timerMapLocation = new Stopwatch();
            timerMapLocation.Start();

            var listUpdateReports = listReports.Where(d => d.LocationId != null).ToList();
            if (!listUpdateReports.Any()) return;

            var lstLocations = await unitOfWork.MDLocationRepository.GetQuery(t => opuIds.Contains(t.MDEnterpriseId))
                            .Select(t => new LocationMinimumTreeNodeViewModel()
                            {
                                Id = t.Id,
                                Name = t.Name,
                                ParentId = t.LocationParentId
                            })
                            .ToListAsync();
            var rootLocations = lstLocations.Where(t => t.ParentId == null).ToList();
            foreach (var location in rootLocations)
                this.UpdateLocationName(location, lstLocations);

            foreach (var report in listUpdateReports)
            {
                report.ParentLocation = lstLocations.Where(l => report.LocationId == l.Id)
                    .Select(l => l.Name)
                    .FirstOrDefault();
            }

            timerMapLocation.Stop();
            //Console.WriteLine($"timerMapLocation.Elapsed.TotalSeconds = {timerMapLocation.Elapsed.TotalSeconds}");
        }

        private void UpdateLocationName(LocationMinimumTreeNodeViewModel parent, List<LocationMinimumTreeNodeViewModel> lstLocations)
        {
            var lstChildLocations = lstLocations.Where(t => t.ParentId == parent.Id);
            foreach (var location in lstChildLocations)
            {
                location.Name = $"{parent.Name}/{location.Name}";
                UpdateLocationName(location, lstLocations);
            }
        }

        private void MapActivity(List<ExportUaucReportFilterModel> listReports)
        {
            var timerMapActivity = new Stopwatch();
            timerMapActivity.Start();

            var listActivityReports = listReports.Where(u => u.Activity != null).ToList();
            foreach (var report in listActivityReports)
                report.Activity = report.Activity.Substring(1, report.Activity.Length - 2);

            timerMapActivity.Stop();
            //Console.WriteLine($"timerMapActivity.Elapsed.TotalSeconds = {timerMapActivity.Elapsed.TotalSeconds}");
        }
    }
}
