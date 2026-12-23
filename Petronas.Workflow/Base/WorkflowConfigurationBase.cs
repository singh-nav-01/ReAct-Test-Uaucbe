using Autofac;
using Petronas.Core.Common;
using Petronas.Model.Entities.Workflow;
using Petronas.Workflow.Core.Helper;
using Petronas.Workflow.Model;
using Petronas.Workflow.Model.ExecutionViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.Base
{
    public class WorkflowConfigurationBase : InformationBase
    {
        #region Fields

        #endregion

        #region Constructor

        public WorkflowConfigurationBase(IComponentContext container) : base(container)
        {
        }

        #endregion

        #region Public methods

        /// <summary>
        /// For cases: create new workflow instance of new record without UI ( command triggered)
        /// </summary>
        /// <param name="workflowConfigurationName"></param>
        /// <param name="recordId"></param>
        /// <returns></returns>
        public async Task GenerateWorkflowInstanceForNewRecordManually(string workflowConfigurationName,
            Guid recordId, WorkflowExecutionParam param)
        {
            var state = await GetCurrentWorkflowState(workflowConfigurationName, recordId);
            if (state == null) return;

            await StateInvokedManually(workflowConfigurationName, state.DisplayName, recordId, param);
        }

        public async Task<string> StateInvokedManually(string workflowConfigurationName, string nextState,
            Guid recordId, WorkflowExecutionParam param, WorkflowTaskAction workflowTaskAction = WorkflowTaskAction.CompleteAllTasks)
        {
            WorkflowExecutionParam = param;
            WorkflowExecutionParam.NextStatus = nextState;

            await InitWorkflowInstance(workflowConfigurationName);

            var workflowState = await GetWorkflowState(workflowConfigurationName, nextState);
            if (workflowState == null) return null;

            if (WorkflowInstance.WorkflowState == null)
            {
                //For retrieve data from WorkflowState
                WorkflowInstance.WorkflowState = await UnitOfWork.WorkflowStateRepository.GetByIdAsync(workflowState.Id);
            }

            var workflowStateResolved = ResolveState(workflowState);

            WorkflowExecutionParam.ParamDatas =
                await InitParamData(workflowStateResolved.WorkflowState.WorkflowConfigurationId);

            workflowStateResolved.WorkflowExecutionParam = WorkflowExecutionParam;

            // Manualy close task of previous states
            await WorkflowHelper.UpdateWorkflowTask(UnitOfWork, workflowConfigurationName, recordId, workflowTaskAction);

            var result = await workflowStateResolved.StateInvoked();

            if (this.WorkflowExecutionParam != null && this.WorkflowExecutionParam.OnPostCommandExecution != null)
            {
                this.WorkflowExecutionParam.OnPostCommandExecution.Invoke(this.RecordId, null, workflowStateResolved.WorkflowState);
            }

            return result;
        }

        /// <summary>
        /// Get workflow information for view
        /// </summary>
        /// <param name="workflowConfigurationName">Workflow Configuration Name</param>
        /// <param name="param">Workflow Param Base object</param>
        /// <returns></returns>
        public async Task<WorkflowViewModel> GetWorkflowInformation(string workflowConfigurationName,
            Model.WorkflowParamBase param)
        {
            var currentWorkflowState = await GetCurrentWorkflowState(workflowConfigurationName, param.RecordId);
            if (currentWorkflowState == null) return null;

            var currentStateResolved = ResolveState(currentWorkflowState);

            WorkflowExecutionParam = new WorkflowExecutionParam
            {
                RecordId = param.RecordId,
                UpdatingData = param.UpdatingData,
                //ParamData = 
            };
            WorkflowExecutionParam.ParamDatas =
                await InitParamData(currentStateResolved.WorkflowState.WorkflowConfigurationId);

            currentStateResolved.WorkflowExecutionParam = WorkflowExecutionParam;

            var result = await currentStateResolved.GetStateInformation();
            result.WorkflowName = workflowConfigurationName;

            return result;
        }

        public async Task Execute(WorkflowExecutionParam param)
        {
            WorkflowExecutionParam = param;

            var command = param.CommandId.HasValue
                ? await UnitOfWork.WorkflowStateCommandRepository.GetQueryById(param.CommandId.Value).Select(t =>
                    new WorkflowStateCommandExecutionViewModel
                    {
                        NextStateId = t.NextStateId,
                        CustomImplementation = t.CustomImplementation,
                        WorkflowConfigurationId = t.WorkflowState.WorkflowConfigurationId,
                        WorkflowConfigurationName = t.WorkflowState.WorkflowConfiguration.Name,
                        WorkflowTaskAction = t.WorkflowTaskAction,
                    }).FirstOrDefaultAsync()
                : null;

            string workflowName = command != null ? command.WorkflowConfigurationName : string.Empty;

            WorkflowExecutionParam.NextStatus = await UnitOfWork.WorkflowStateRepository.GetQuery(t => t.Id == command.NextStateId)
                .Select(t => t.DisplayName).FirstOrDefaultAsync();

            await InitWorkflowInstance(workflowName);

            if (WorkflowInstance.WorkflowState == null && command != null && command.NextStateId.HasValue)
            {
                //For retrieve data from WorkflowState
                WorkflowInstance.WorkflowState = await UnitOfWork.WorkflowStateRepository.GetByIdAsync(command.NextStateId.Value);
            }

            if (command != null)
            {
                WorkflowExecutionParam.ParamDatas = await InitParamData(command.WorkflowConfigurationId);
            }

            var commandResolved = ResolveStateCommand(command);

            //Validate permission before excute command
            if (!await IsHavePermission(command, commandResolved))
                throw new ArgumentException(Constant.ErrorFromServer + "Your account don't have permission to do this action!");

            await commandResolved.Execute();
        }

        #endregion

        #region Private methods

        private async Task<bool> IsHavePermission(WorkflowStateCommandExecutionViewModel command, WorkflowStateCommandBase commandResolved)
        {
            //command nul cann't check
            if (command == null)
                return true;

            //Don't allow check 
            if (!command.IsAllowPermissionChecking)
                return true;

            //WorkflowState nul cann't check
            if (WorkflowInstance.WorkflowState == null)
                return true;

            return await commandResolved.IsPermissionValid(WorkflowInstance.WorkflowState.Id);

        }

        private async Task<WorkflowStateExecutionViewModel> GetCurrentWorkflowState(string workflowConfigurationName,
            Guid recordId)
        {
            //get state in workflow instance
            var currentState = await UnitOfWork.WorkflowInstanceRepository
                .GetQuery(m => m.RecordId == recordId
                               && m.WorkflowState != null
                               && m.WorkflowState.WorkflowConfiguration.Name == workflowConfigurationName)
                .Select(m => new WorkflowStateExecutionViewModel
                {
                    Id = m.WorkflowState.Id,
                    WorkflowConfigurationId = m.WorkflowState.WorkflowConfigurationId,
                    DisplayName = m.WorkflowState.DisplayName,
                    CustomImplementation = m.WorkflowState.CustomImplementation
                })
                .FirstOrDefaultAsync();
            if (currentState != null) return currentState;

            //get first state of workflow configuration if workflow instance is not found
            return await UnitOfWork.WorkflowStateRepository
                .GetQuery(m => m.WorkflowConfiguration.Name == workflowConfigurationName
                               && m.IsBegin)
                .Select(m => new WorkflowStateExecutionViewModel
                {
                    Id = m.Id,
                    WorkflowConfigurationId = m.WorkflowConfigurationId,
                    DisplayName = m.DisplayName,
                    CustomImplementation = m.CustomImplementation,
                    DefaultMode = m.DefaultMode
                })
                .FirstOrDefaultAsync();
        }

        private async Task<WorkflowStateExecutionViewModel> GetWorkflowState(string workflowConfigurationName,
            string stateName)
        {

            var state = await UnitOfWork.WorkflowStateRepository
                .GetQuery(m => m.WorkflowConfiguration.Name == workflowConfigurationName
                               && m.DisplayName == stateName)
                .Select(m => new WorkflowStateExecutionViewModel
                {
                    Id = m.Id,
                    WorkflowConfigurationId = m.WorkflowConfigurationId,
                    DisplayName = m.DisplayName,
                    CustomImplementation = m.CustomImplementation,
                    DefaultMode = m.DefaultMode
                })
                .FirstOrDefaultAsync();

            return state;
        }

        private async Task InitWorkflowInstance(string workflowName = "")
        {
            // check workflowInstance
            WorkflowInstance = await UnitOfWork.WorkflowInstanceRepository.GetQuery()
                .FirstOrDefaultAsync(t => t.RecordId == WorkflowExecutionParam.RecordId
                && (string.IsNullOrEmpty(workflowName) || t.WorkflowState.WorkflowConfiguration.Name == workflowName));

            if (WorkflowInstance == null)
            {
                WorkflowInstance = new WorkflowInstance
                {
                    Id = Guid.NewGuid(),
                    RecordId = RecordId
                };
            }
        }

        private async Task<Dictionary<string, object>> InitParamData(Guid workflowConfigurationId)
        {
            var parameters = await UnitOfWork.WorkflowParameterRepository.GetQuery(t =>
                t.WorkflowConfigurationId == workflowConfigurationId).Select(t => new
                {
                    t.Name,
                    t.CustomImplementation
                }).ToListAsync();

            var result = new Dictionary<string, object>();

            foreach (var parameter in parameters)
            {
                result.Add(parameter.Name, await ResolveParam(parameter.CustomImplementation));
            }

            return result;
        }

        public Task<WorkflowViewModel> GetWorkflowInformation(string facilityReport, WorkflowParamBase workflowParamBase)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}