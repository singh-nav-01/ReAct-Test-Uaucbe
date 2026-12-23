using Autofac;
using log4net;
using Newtonsoft.Json;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Model;
using Petronas.Data.Infrastructure;
using Petronas.Model.Entities.Workflow;
using Petronas.Workflow.Base;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Finding.State
{
    public class CustomImplementationStateOpen : WorkflowStateBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");

        public CustomImplementationStateOpen(IComponentContext context) : base(context)
        {
            ilog.Info("Runing Custom State ");
        }

        public override async System.Threading.Tasks.Task PostStateExecutionAsync()
        {
            var entity = await UnitOfWork.FindingRepository.GetByIdAsync(WorkflowExecutionParam.RecordId);
            if (entity != null)
            {
                var wflInstance = await UnitOfWork.WorkflowInstanceRepository
                    .GetQuery()
                    .Where(c => c.RecordId == WorkflowExecutionParam.RecordId)
                    .FirstOrDefaultAsync();
                if (wflInstance != null && WorkflowState.DisplayName == Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Open)
                {
                    //clear task endorser in uaucreport
                    var task = await UnitOfWork.WorkflowTaskViewRepository
                        .GetQuery()
                        .Where(c => c.RecordId == entity.UAUCReportId && c.Status == Constant.TaskStatus.Open)
                        .FirstOrDefaultAsync();
                    if (task != null)
                    {
                        task.Status = Constant.TaskStatus.Completed;
                        UnitOfWork.WorkflowTaskViewRepository.Update(task);
                        await UnitOfWork.SaveChangesAsync();

                        //create record for Workflow Task Queue
                        await SendTaskToAzureEventGrid(UnitOfWork, task);
                    }
                }
            }
        }

        private static async Task SendTaskToAzureEventGrid(IPetronasUnitOfWork unitOfWork, WorkflowTaskView task)
        {
            if (task == null) return;

            //create records
            var applicationName = CommonHelper.GetAppSetting(Constant.Configuration.ApplicationName);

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
                Data = JsonConvert.SerializeObject(workflowTaskEventGridModel),
                Subject = applicationName,
                EventType = Constant.EventGridEventType.WorkflowTaskViewRemove.ToString(),
                ReferenceId = task.Id
            };

            var listEventGridLogItem = new List<EventGridLog> { eventGridLog };


            await unitOfWork.EventGridLogRepository.SendToAzureEventGrid(listEventGridLogItem);
        }

    }
}
