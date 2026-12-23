using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Model;
using Petronas.Data.Infrastructure;
using Petronas.Model.Entities.Workflow;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.Core.Helper
{
    public static class WorkflowHelper
    {
        public static async Task UpdateWorkflowTask(IPetronasUnitOfWork unitOfWork, string workflowName, Guid recordId, WorkflowTaskAction workflowTaskAction)
        {
            if (workflowTaskAction != WorkflowTaskAction.None)
            {
                List<WorkflowTaskView> allTasks = await unitOfWork.WorkflowTaskViewRepository
                    .GetQuery(t => t.WorkflowName == workflowName && t.RecordId == recordId && t.Status == Constant.TaskStatus.Open)
                    .ToListAsync();

                foreach (WorkflowTaskView task in allTasks)
                {
                    if (workflowTaskAction == WorkflowTaskAction.CompleteAllTasks)
                    {
                        task.Status = Constant.TaskStatus.Completed;
                    }
                    else
                    {
                        task.IsDeleted = true;
                    }

                    unitOfWork.WorkflowTaskViewRepository.Update(task);
                }

                //create record for Workflow Task Queue
                await SendTaskToAzureEventGrid(unitOfWork, allTasks);
            }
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
