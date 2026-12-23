using Autofac;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Model;
using Petronas.Data.Helper;
using Petronas.Model.Entities.Workflow;
using Petronas.Workflow.Model;
using Petronas.Workflow.Model.ExecutionViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.Base
{
    public class WorkflowTaskBase : InformationBase
    {
        #region Field

        public WorkflowTaskExecutionViewModel WorkflowStateTask { get; set; }

        #endregion

        public WorkflowTaskBase(IComponentContext container) : base(container) { }


        #region Methods
        public virtual bool IsSendTask()
        {
            return true;
        }

        public virtual bool ShouldSendToRole()
        {
            return false;
        }

        public async Task SendTask(WorkflowExecutionParam param = null)
        {

            WorkflowTaskViewViewModel taskViewModel = GetTaskView(this);

            //TODO: ThienDD3 - custom From information for Integration function with external system
            string fromDisplayName = string.Empty;
            if (param != null
                && param.IsIntegration
                && !string.IsNullOrEmpty(param.TriggerByDisplayName))
            {
                fromDisplayName = param.TriggerByDisplayName;
            }
            else
            {
                //TODO get from context
                fromDisplayName = await UserHelper.GetUserDisplayNameByIdAsync(UnitOfWork, SignInManager.CurrentUserId);
            }

            var taskViewEntity = new WorkflowTaskView
            {
                Id = Guid.NewGuid(),
                RequireAction = WorkflowStateTask.RequiredAction,
                RecordId = RecordId,
                ViewedRecordId = taskViewModel.CustomRecordId.HasValue ? taskViewModel.CustomRecordId.Value : RecordId,
                From = fromDisplayName,
                DueDate = taskViewModel.DueDate,
                ReferenceNo = taskViewModel.ReferenceNo,
                RecordStatus = WorkflowStateTask.WorkflowStateDisplayName,
                Title = taskViewModel.Title,
                Url = taskViewModel.FullURL,
                Status = Constant.TaskStatus.Open,
                WorkflowName = WorkflowInstance.WorkflowState != null ? WorkflowInstance.WorkflowState.WorkflowConfiguration.Name : string.Empty,
            };

            UnitOfWork.WorkflowTaskViewRepository.Add(taskViewEntity);

            var lstUserEmailForRole = await AddTaskViewAuthorizeForRoles(taskViewEntity);
            var lstUserEmailForUser = await AddTaskViewAuthorizeForUsers(taskViewEntity);

            await SendTaskToAzureEventGrid(taskViewEntity, lstUserEmailForRole, lstUserEmailForUser);

        }

        public List<Guid> GetUserIdsInRole(string roleName)
        {
            var userInRole = UnitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery()
                .Where(x => x.RoleGroupProperty.Role.Name.ToLower().Equals(roleName) && x.IsActive)
                .Select(x => x.UserId).ToList();
            return userInRole;
        }

        private async Task<List<string>> AddTaskViewAuthorizeForUsers(WorkflowTaskView taskViewEntity)
        {
            var lstActorForUsers = WorkflowStateTask.Actors.Where(t =>
                !string.IsNullOrEmpty(t.ParameterValue) || !string.IsNullOrEmpty(t.CustomImplementation));

            var lstUserId = new List<Guid>();

            foreach (var actor in lstActorForUsers)
            {
                if (WorkflowExecutionParam.ActorDictionary.ContainsKey(actor.Id))
                {
                    foreach (var userId in WorkflowExecutionParam.ActorDictionary[actor.Id])
                    {
                        var taskAuthorizeEntity = new WorkflowTaskViewAuthorize()
                        {
                            WorkflowTaskViewId = taskViewEntity.Id,
                            UserId = userId,
                            IsSendToRole = false,
                        };
                        if (actor.RoleId.HasValue && string.IsNullOrEmpty(actor.CustomImplementation))
                        {
                            taskAuthorizeEntity.RoleId = actor.RoleId;
                        }
                        UnitOfWork.WorkflowTaskViewAuthorizeRepository.Add(taskAuthorizeEntity);

                        lstUserId.Add(userId);
                    }
                }
            }

            if (!lstUserId.Any()) return null;

            //get all user email by roleIds
            var lstUserEmail = await UnitOfWork.UserRepository
                .GetQuery(m => lstUserId.Contains(m.Id))
                .Select(m => m.Email)
                .ToListAsync();

            return lstUserEmail;

        }

        private async Task<List<string>> AddTaskViewAuthorizeForRoles(WorkflowTaskView taskViewEntity)
        {
            List<Guid> allowedRoleIds = await GetAllowRoleIds();

            foreach (Guid roleId in allowedRoleIds)
            {
                var taskAuthorizeEntity = new WorkflowTaskViewAuthorize()
                {
                    WorkflowTaskViewId = taskViewEntity.Id,
                    RoleId = roleId,
                    IsSendToRole = true
                };
                UnitOfWork.WorkflowTaskViewAuthorizeRepository.Add(taskAuthorizeEntity);
            }

            //get all user email by roleIds
            if (!allowedRoleIds.Any()) return null;

            var lstUserEmail = await UnitOfWork.MDRoleGroupPropertyRepository
                .GetQuery(m => allowedRoleIds.Contains(m.RoleId))
                .SelectMany(m => m.RoleGroupPropertyUserMappings.Select(c => c.User.Email))
                .ToListAsync();

            return lstUserEmail;
        }

        private async Task SendTaskToAzureEventGrid(
            WorkflowTaskView task,
            List<string> lstUserEmailForRole,
            List<string> lstUserEmailForUser)
        {
            if (task == null) return;
            if (lstUserEmailForRole == null) lstUserEmailForRole = new List<string>();
            if (lstUserEmailForUser == null) lstUserEmailForUser = new List<string>();

            var lstUserEmailForQueue = lstUserEmailForRole.Union(lstUserEmailForUser)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Select(m => m.Trim())
                .Distinct()
                .ToList();
            if (!lstUserEmailForQueue.Any()) return;

            //get json data for workflow task
            var userEmailsForQueue = string.Join(";", lstUserEmailForQueue);
            var applicationName = CommonHelper.GetAppSetting(Constant.Configuration.ApplicationName);

            var workflowTaskEventGridModel = new WorkflowTaskEventGridModel
            {
                ApplicationName = applicationName,
                UserEmails = userEmailsForQueue,
                Status = WorkflowStateTask.WorkflowStateDisplayName,
                Url = UrlHelper.GetFullClientUrl(task.Url),
                RequireAction = task.RequireAction,
                Title = task.Title,
                From = task.From,
                ReferenceNo = task.ReferenceNo,
                DueDate = task.DueDate,
                ReferenceId = task.Id,
                InsertedAt = DateTime.Now
            };

            var eventGridLog = new EventGridLog
            {
                Id = Guid.NewGuid(),
                Data = Newtonsoft.Json.JsonConvert.SerializeObject(workflowTaskEventGridModel),
                Subject = applicationName,
                EventType = Constant.EventGridEventType.WorkflowTaskViewAdd.ToString(),
                ReferenceId = task.Id
            };
            var listEventGridLogItem = new List<EventGridLog> { eventGridLog };

            await UnitOfWork.EventGridLogRepository.SendToAzureEventGrid(listEventGridLogItem);
        }

        protected virtual List<AllowedCustomUser> GetAllowedUsers()
        {
            return new List<AllowedCustomUser>();
        }

        public virtual WorkflowTaskViewViewModel GetTaskView(WorkflowTaskBase task)
        {
            var rootUrl = CommonHelper.GetAppSetting(Constant.Configuration.CLIENT_URL);
            if (rootUrl == null)
            {
                rootUrl = string.Empty;
            }
            var taskView = new WorkflowTaskViewViewModel()
            {
                RequireAction = WorkflowStateTask.RequiredAction,
                CustomRecordId = WorkflowInstance.RecordId,
                From = SignInManager.CurrentUserName,
                FullURL = "/" + GetUrl(),
                InsertedAt = DateTime.Now,
                DueDate = WorkflowExecutionParam.Duedate != null ? WorkflowExecutionParam.Duedate : null,
                Title = !string.IsNullOrEmpty(WorkflowExecutionParam.Title)
                    ? WorkflowExecutionParam.Title
                    : GetPropValue(WorkflowExecutionParam.UpdatingData, "Title").ToString(),
                RecordStatus = WorkflowInstance.WorkflowState != null
                    ? WorkflowInstance.WorkflowState.DisplayName
                    : string.Empty,
                ReferenceNo = !string.IsNullOrEmpty(WorkflowExecutionParam.ReferenceNo)
                    ? WorkflowExecutionParam.ReferenceNo
                    : GetPropValue(WorkflowExecutionParam.UpdatingData, "ReferenceNo").ToString(),
            };
            return taskView;
        }

        #endregion

        private async Task<List<Guid>> GetAllowRoleIds()
        {

            return WorkflowStateTask.Actors
                .Where(t => t.RoleId.HasValue && string.IsNullOrEmpty(t.ParameterValue) &&
                            string.IsNullOrEmpty(t.CustomImplementation)).Select(t => t.RoleId.Value).ToList();
        }

        protected Guid GetRoleIdFromRoleName(string roleName)
        {
            Guid roleId = UnitOfWork.RoleRepository.GetQuery().Where(t => t.Name == roleName).Select(t => t.Id).FirstOrDefault();
            return roleId;
        }

        protected async Task<Dictionary<string, Guid>> GetRoleIdsFromRoleNames(List<string> roleNames)
        {
            roleNames = roleNames.Distinct().ToList();
            var roleIds = await UnitOfWork.RoleRepository.GetQuery().Where(t => roleNames.Contains(t.Name)).ToDictionaryAsync(t => t.Name, t => t.Id);
            return roleIds;
        }

        private string GetUrl()
        {
            var url = WorkflowStateTask.UrlForDetail;
            if (url.Contains("{recordId}"))
            {
                url = url.Replace("{recordId}", WorkflowExecutionParam.RecordId.ToString());
                return url;
            }
            return ReplaceByParam(WorkflowStateTask.UrlForDetail);
        }
    }
}
