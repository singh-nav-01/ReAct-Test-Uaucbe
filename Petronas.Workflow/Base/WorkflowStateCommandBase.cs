using Autofac;
using Petronas.Model.Entities.Workflow;
using Petronas.Workflow.Core.Helper;
using Petronas.Workflow.Model.ExecutionViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.Base
{
    public class WorkflowStateCommandBase : InformationBase
    {
        #region Fields

        public WorkflowStateCommandExecutionViewModel Command { get; set; }

        public List<WorkflowActor> WorkflowActors { get; set; }

        #endregion

        public WorkflowStateCommandBase(IComponentContext container) : base(container)
        {
        }

        public virtual bool IsCompleteTask()
        {
            return true;
        }

        public virtual async Task PreCommandExecution()
        {
            if (this.WorkflowExecutionParam != null && this.WorkflowExecutionParam.OnPreCommandExecution != null)
            {
                this.WorkflowExecutionParam.OnPreCommandExecution.Invoke(this.RecordId, this.Command);
            }
        }

        public async Task<bool> IsPermissionValid(Guid workflowStateId)
        {
            var actors = await UnitOfWork.WorkflowActorRepository.GetQuery()
               .Where(t => t.WorkflowStateCommandAuthorizes.Any(x => x.WorkflowStateCommand.WorkflowStateId == workflowStateId))
               .Select(t => new WorkflowActorExecutionViewModel
               {
                   Id = t.Id,
                   CustomImplementation = t.CustomImplementation,
                   IsFilterByMdEnterprise = t.IsFilterByMdEnterprise,
                   ParameterValue = t.ParameterValue,
                   RoleId = t.RoleId,
               }).ToListAsync();

            foreach (var actor in actors)
            {
                var actorCustom = ResolveActor(actor);
                if (await actorCustom.IsAllowed())
                    return true;
            }

            return false;
        }

        public async Task Execute()
        {
            WorkflowStateBase nextStateResolved = null;

            if (Command != null)
            {
                string nextCustomStateInternalName = await GetNextCustomStateInternalName();

                if (string.IsNullOrEmpty(nextCustomStateInternalName))
                {
                    nextStateResolved = await GetNextStateByCommand();
                }
                else
                {
                    nextStateResolved = await GetStateByInternalName(nextCustomStateInternalName);
                }

                await PreCommandExecution();

                if (IsCompleteTask())
                {
                    await CompleteTask();
                }

                await nextStateResolved.StateInvoked();

                await PostCommandExecution();
            }
            else
            {
                nextStateResolved = await GetNextStateByParam();
                await nextStateResolved.StateInvoked();
            }

            if (this.WorkflowExecutionParam != null && this.WorkflowExecutionParam.OnPostCommandExecution != null)
            {
                this.WorkflowExecutionParam.OnPostCommandExecution.Invoke(this.RecordId, this.Command, nextStateResolved.WorkflowState);
            }
        }
        public async Task CompleteTask()
        {
            string workflowName = WorkflowInstance.WorkflowState != null ? WorkflowInstance.WorkflowState.WorkflowConfiguration.Name : string.Empty;

            await WorkflowHelper.UpdateWorkflowTask(UnitOfWork, workflowName, RecordId, Command.WorkflowTaskAction);
        }

        private async Task<WorkflowStateBase> GetNextStateByCommand()
        {
            if (Command.NextStateId.HasValue)
            {
                return await GetStateByStateId(Command.NextStateId.Value);
            }
            return null;
        }

        private async Task<WorkflowStateBase> GetNextStateByParam()
        {
            if (WorkflowExecutionParam.StateId.HasValue)
            {
                return await GetStateByStateId(WorkflowExecutionParam.StateId.Value);
            }
            return null;
        }

        private async Task<WorkflowStateBase> GetStateByStateId(Guid workflowStateId)
        {
            if (Command.NextStateId.HasValue)
            {
                var state = await UnitOfWork.WorkflowStateRepository.GetQueryById(workflowStateId)
                    .Select(m => new WorkflowStateExecutionViewModel
                    {
                        Id = m.Id,
                        WorkflowConfigurationId = m.WorkflowConfigurationId,
                        DisplayName = m.DisplayName,
                        CustomImplementation = m.CustomImplementation,
                        DefaultMode = m.DefaultMode
                    })
                    .FirstOrDefaultAsync();
                if (state != null)
                    return ResolveState(state);
            }
            return null;
        }

        private async Task<WorkflowStateBase> GetStateByInternalName(string workflowStateInternalName)
        {
            if (Command.NextStateId.HasValue)
            {
                var state = await UnitOfWork.WorkflowStateRepository.GetQuery()
                    .Where(t => t.InternalName == workflowStateInternalName)
                    .Select(m => new WorkflowStateExecutionViewModel
                    {
                        Id = m.Id,
                        WorkflowConfigurationId = m.WorkflowConfigurationId,
                        DisplayName = m.DisplayName,
                        CustomImplementation = m.CustomImplementation,
                        DefaultMode = m.DefaultMode
                    })
                    .FirstOrDefaultAsync();
                if (state != null)
                    return ResolveState(state);
            }
            return null;
        }

        /// <summary>
        /// Define custom next state after this command triggered
        /// if result empty: no state can be involke
        /// </summary>
        /// <returns>if result empty: no state can be involke</returns>
        public virtual async Task<string> GetNextCustomStateInternalName()
        {
            return string.Empty;
        }

        public virtual async Task<string> PostCommandExecution()
        {
            return string.Empty;
        }

        #region Methods
        public virtual async Task<bool> AllowedCommand()
        {
            return true;
        }
        #endregion
    }
}
