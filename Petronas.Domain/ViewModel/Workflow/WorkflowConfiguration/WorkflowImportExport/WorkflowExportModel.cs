using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport
{
    public class WorkflowExportModel : ICloneable
    {
        public List<WorkflowConfigurationModel> WorkflowConfigurations { get; set; }

        public List<WorkflowControlModel> WorkflowControls { get; set; }

        public List<WorkflowStateModel> WorkflowStates { get; set; }

        public List<WorkflowStateControlModel> WorkflowStateControls { get; set; }

        public List<WorkflowStateControlAuthorizeModel> WorkflowStateControlAuthorizes { get; set; }

        public List<WorkflowStateCommandModel> WorkflowCommands { get; set; }

        public List<WorkflowStateCommandAuthorizeModel> WorkflowCommandAuthorizes { get; set; }

        public List<WorkflowStateTaskModel> WorkflowStateTasks { get; set; }
        public List<WorkflowStateTaskAuthorizeModel> WorkflowStateTaskAuthorizes { get; set; }

        public List<WorkflowStateEmailModel> WorkflowStateEmails { get; set; }
        public List<WorkflowStateEmailAuthorizeModel> WorkflowStateEmailAuthorizes { get; set; }

        public List<WorkflowActorModel> WorkflowActors { get; set; }

        public List<WorkflowParameterModel> WorkflowParameters { get; set; }

        public object Clone()
        {
            var cloneObj = (WorkflowExportModel)MemberwiseClone();
            cloneObj.WorkflowConfigurations = new List<WorkflowConfigurationModel>();
            cloneObj.WorkflowControls = new List<WorkflowControlModel>();
            cloneObj.WorkflowStates = new List<WorkflowStateModel>();
            cloneObj.WorkflowStateControls = new List<WorkflowStateControlModel>();
            cloneObj.WorkflowStateControlAuthorizes = new List<WorkflowStateControlAuthorizeModel>();
            cloneObj.WorkflowCommands = new List<WorkflowStateCommandModel>();
            cloneObj.WorkflowCommandAuthorizes = new List<WorkflowStateCommandAuthorizeModel>();
            cloneObj.WorkflowStateTasks = new List<WorkflowStateTaskModel>();
            cloneObj.WorkflowStateTaskAuthorizes = new List<WorkflowStateTaskAuthorizeModel>();
            cloneObj.WorkflowStateEmails = new List<WorkflowStateEmailModel>();
            cloneObj.WorkflowStateEmailAuthorizes = new List<WorkflowStateEmailAuthorizeModel>();
            cloneObj.WorkflowActors = new List<WorkflowActorModel>();
            cloneObj.WorkflowParameters = new List<WorkflowParameterModel>();

            foreach (var configuration in WorkflowConfigurations)
            {
                cloneObj.WorkflowConfigurations.Add((WorkflowConfigurationModel)configuration.Clone());
            }

            foreach (var control in WorkflowControls)
            {
                cloneObj.WorkflowControls.Add((WorkflowControlModel)control.Clone());
            }

            foreach (var state in WorkflowStates)
            {
                cloneObj.WorkflowStates.Add((WorkflowStateModel)state.Clone());
            }

            foreach (var stateControl in WorkflowStateControls)
            {
                cloneObj.WorkflowStateControls.Add((WorkflowStateControlModel)stateControl.Clone());
            }

            foreach (var stateControlAuthorize in WorkflowStateControlAuthorizes)
            {
                cloneObj.WorkflowStateControlAuthorizes.Add(
                    (WorkflowStateControlAuthorizeModel)stateControlAuthorize.Clone());
            }

            foreach (var command in WorkflowCommands)
            {
                cloneObj.WorkflowCommands.Add((WorkflowStateCommandModel)command.Clone());
            }

            foreach (var commandAuthorize in WorkflowCommandAuthorizes)
            {
                cloneObj.WorkflowCommandAuthorizes.Add(
                    (WorkflowStateCommandAuthorizeModel)commandAuthorize.Clone());
            }

            foreach (var stateTask in WorkflowStateTasks)
            {
                cloneObj.WorkflowStateTasks.Add((WorkflowStateTaskModel)stateTask.Clone());
            }

            foreach (var stateTaskAuthorize in WorkflowStateTaskAuthorizes)
            {
                cloneObj.WorkflowStateTaskAuthorizes.Add(
                    (WorkflowStateTaskAuthorizeModel)stateTaskAuthorize.Clone());
            }

            foreach (var stateEmail in WorkflowStateEmails)
            {
                cloneObj.WorkflowStateEmails.Add((WorkflowStateEmailModel)stateEmail.Clone());
            }

            foreach (var stateEmailAuthorize in WorkflowStateEmailAuthorizes)
            {
                cloneObj.WorkflowStateEmailAuthorizes.Add(
                    (WorkflowStateEmailAuthorizeModel)stateEmailAuthorize.Clone());
            }

            foreach (var actor in WorkflowActors)
            {
                cloneObj.WorkflowActors.Add(
                    (WorkflowActorModel)actor.Clone());
            }

            foreach (var param in WorkflowParameters)
            {
                cloneObj.WorkflowParameters.Add(
                    (WorkflowParameterModel)param.Clone());
            }

            return cloneObj;
        }
    }
}