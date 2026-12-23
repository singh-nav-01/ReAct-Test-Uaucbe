using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Model;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using Petronas.Model.Entities;
using Petronas.Model.Entities.Workflow;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class EndorseUaucReportInSearchHandler : BaseHandler, ICommandHandler<EndorseInSearchCommand, bool>
    {
        private readonly IComponentContext _componentContext;
        public EndorseUaucReportInSearchHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext) : base(unitOfWork)
        {
            _componentContext = componentContext;
        }
        public bool Execute(EndorseInSearchCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(EndorseInSearchCommand request)
        {
            if (request.Items is null)
            {
                return false;
            }

            var lstReportIds = request.Items.Select(t => t.Id).ToList();

            var reports = unitOfWork.UAUCReportRepository
                .GetQuery()
                .Where(x => lstReportIds.Contains(x.Id)).ToList();

            var actionItems = unitOfWork.ActionItemRepository.GetQuery()
                .Where(x => !x.IsDeleted && lstReportIds.Contains(x.UAUCReportId)).ToList();

            var wfBase = new WorkflowConfigurationBase(_componentContext);

            foreach (var report in reports)
            {
                var requestItem = request.Items.FirstOrDefault(t => t.Id == report.Id);
                if (requestItem == null)
                {
                    continue;
                }

                if (report.IsProcessSafety != requestItem.IsProcessSafety && requestItem.IsProcessSafety.HasValue)
                {
                    report.IsProcessSafety = requestItem.IsProcessSafety.Value;
                }

                if (requestItem.IsClosed &&
                    !CheckActionItem(report.Id, actionItems))
                {
                    await wfBase.StateInvokedManually(WorkflowConfigurationConstant.WorkflowName.UAUCReport,
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed, report.Id,
                        new WorkflowExecutionParam
                        {
                            RecordId = report.Id,
                            UpdatingData = report,
                            Title = report.Observation,
                            ReferenceNo = report.ReportNo,
                            OnPostCommandExecution = (recordId, wfCommand, state) =>
                            {
                                report.Status = state.DisplayName;
                                report.ClosureRemark = requestItem.Remark;
                                return "";
                            },
                            UserRemark = requestItem.Remark
                        });
                }
                else
                {
                    await wfBase.StateInvokedManually(WorkflowConfigurationConstant.WorkflowName.UAUCReport,
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Endorsed, report.Id,
                        new WorkflowExecutionParam
                        {
                            RecordId = report.Id,
                            UpdatingData = report,
                            Title = report.Observation,
                            ReferenceNo = report.ReportNo,
                            OnPostCommandExecution = (recordId, wfCommand, state) =>
                            {
                                report.Status = state.DisplayName;
                                report.Remark = requestItem.Remark;
                                report.EndorsedDate = DateTime.Now;
                                return "";
                            },
                            UserRemark = requestItem.Remark
                        });
                }
                unitOfWork.UAUCReportRepository.Update(report);
                await CompleteTask(report.Id, Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement);
            }

            await unitOfWork.SaveChangesAsync();
            return true;

        }

        private bool CheckActionItem(Guid reportId, List<ActionItem> actionItems)
        {
            var findingIds = unitOfWork.FindingRepository
                .GetQuery()
                .Where(x => x.UAUCReportId == reportId).Select(x => x.Id).ToList();

            if (!findingIds.Any())
            {
                return false;
            }
            else
            {
                var lstActionItems = actionItems.Where(x => findingIds.Contains(x.FindingId));
                if (!lstActionItems.Any())
                {
                    return false;
                }
            }
            return true;
        }

        public async Task CompleteTask(Guid recordId, string taskName)
        {
            var wfTaskViews = unitOfWork.WorkflowTaskViewRepository
                .GetQuery(t => t.RecordId == recordId && t.RecordStatus == taskName).ToList();
            if (!wfTaskViews.Any())
                return;
            foreach (var wfTaskView in wfTaskViews)
            {
                wfTaskView.Status = Constant.TaskStatus.Completed;
                unitOfWork.WorkflowTaskViewRepository.Update(wfTaskView);
            }

            //create record for Workflow Task Queue
            await SendTaskToAzureEventGrid(unitOfWork, wfTaskViews);
        }

        private static async Task SendTaskToAzureEventGrid(IPetronasUnitOfWork unitOfWork, List<WorkflowTaskView> allTasks)
        {
            if (!allTasks.Any()) return;

            //create records
            var applicationName = CommonHelper.GetAppSetting(Constant.Configuration.ApplicationName);
            var listEventGridLogItem = new List<EventGridLog>();
            foreach (var task in allTasks)
            {
                var workflowTaskEventGridModel = new WorkflowTaskEventGridModel
                {
                    ApplicationName = applicationName,
                    Url = UrlHelper.GetFullClientUrl(task.Url),
                    RequireAction = task.RequireAction,
                    Title = task.Title,
                    From = task.From,
                    ReferenceNo = task.ReferenceNo,
                    DueDate = task.DueDate,
                    ReferenceId = task.Id,
                    InsertedAt = task.InsertedAt
                };

                var eventGridLog = new EventGridLog
                {
                    Id = Guid.NewGuid(),
                    Data = Newtonsoft.Json.JsonConvert.SerializeObject(workflowTaskEventGridModel),
                    Subject = applicationName,
                    EventType = Constant.EventGridEventType.WorkflowTaskViewRemove.ToString(),
                    ReferenceId = task.Id
                };
                listEventGridLogItem.Add(eventGridLog);
            }

            await unitOfWork.EventGridLogRepository.SendToAzureEventGrid(listEventGridLogItem);
        }
    }

}

