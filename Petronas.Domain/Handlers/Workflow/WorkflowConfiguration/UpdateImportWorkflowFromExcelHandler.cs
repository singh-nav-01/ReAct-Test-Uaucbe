using AutoMapper;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.Workflow.WorkflowConfiguration;
using Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration.WorkflowImportExport;
using Petronas.Model;
using Petronas.Model.Entities.Workflow;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EnumHelper = Petronas.Domain.Helpers.EnumHelper;

namespace Petronas.Domain.Handlers.Workflow.WorkflowConfiguration
{
    public class UpdateImportWorkflowFromExcelHandler : BaseHandler, ICommandHandler<WorkflowImportCommand, bool>
    {
        private readonly IApplicationSignInManager _applicationSignInManager;

        public UpdateImportWorkflowFromExcelHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager applicationSignInManager) :
            base(unitOfWork)
        {
            _applicationSignInManager = applicationSignInManager;
        }

        public async Task<bool> ExecuteAsync(WorkflowImportCommand request)
        {
            try
            {
                List<CommandErrorMessage> errorMessages;
                RetrieveWorkflowData(request.ExcelFileStream, out errorMessages);

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        #region Private Methods

        public Dictionary<string, Type> GetColumns<T>()
        {
            var baseColumns = new List<string>
            {
                "Id",
                "IsDeleted"
            };
            return typeof(T).GetProperties().Where(t => !t.GetGetMethod().IsVirtual || baseColumns.Contains(t.Name))
                .ToDictionary(t => t.Name, t => t.PropertyType);
        }

        private void RetrieveWorkflowData(Stream excelFileStream, out List<CommandErrorMessage> errorMessages)
        {
            List<WorkflowConfigurationModel> workflows;
            List<WorkflowActorModel> actors;
            List<WorkflowParameterModel> parameters;
            List<WorkflowControlModel> controls;
            List<WorkflowStateModel> states;
            List<WorkflowStateControlModel> stateControls;
            List<WorkflowStateControlAuthorizeModel> stateControlAuthorizes;
            List<WorkflowStateCommandModel> commands;
            List<WorkflowStateCommandAuthorizeModel> commandAuthorizes;
            List<WorkflowStateTaskModel> stateTasks;
            List<WorkflowStateTaskAuthorizeModel> stateTaskAuthorizes;
            List<WorkflowStateEmailModel> stateEmails;
            List<WorkflowStateEmailAuthorizeModel> stateEmailsAuthorize;

            var configurationMembers = GetColumns<WorkflowConfigurationModel>();

            var actorMembers = GetColumns<WorkflowActorModel>();

            var parameterMembers = GetColumns<WorkflowParameterModel>();

            var stateEmailMembers = GetColumns<WorkflowStateEmailModel>();

            var stateEmailsAuthorizeMembers = GetColumns<WorkflowStateEmailAuthorizeModel>();

            var controlMembers = GetColumns<WorkflowControlModel>();

            var stateMembers = GetColumns<WorkflowStateModel>();

            var stateControlMembers = GetColumns<WorkflowStateControlModel>();

            var stateControlAuthorizeMembers = GetColumns<WorkflowStateControlAuthorizeModel>();

            var commandMembers = GetColumns<WorkflowStateCommandModel>();

            var commandAuthorizeMembers = GetColumns<WorkflowStateCommandAuthorizeModel>();

            var stateTaskMembers = GetColumns<WorkflowStateTaskModel>();

            var workflowStateTaskAuthorizeMembers = GetColumns<WorkflowStateTaskAuthorizeModel>();

            using (var document = SpreadsheetDocument.Open(excelFileStream, false))
            {
                errorMessages = new List<CommandErrorMessage>();
                if (document == null)
                {
                    throw new ArgumentException("document is null");
                }

                #region Configuration

                workflows = RetrieveSheetData(document, "Configuration",
                        typeof(WorkflowConfigurationModel), configurationMembers)
                    .Select(x => (WorkflowConfigurationModel)x)
                    .ToList();

                //Update Configuration 

                foreach (var updatedData in workflows)
                {
                    var updatedEntity =
                        Mapper.Map<Model.Entities.Workflow.WorkflowConfiguration>(updatedData);
                    MassageEntity(updatedEntity);
                    unitOfWork.WorkflowConfigurationRepository.Save(updatedEntity);
                }

                #endregion

                #region Controls

                var configurationIds = workflows.Select(x => x.Id).ToList();

                controls = RetrieveSheetData(document, "Control",
                        typeof(WorkflowControlModel), controlMembers)
                    .Select(x => (WorkflowControlModel)x)
                    .Where(x => configurationIds.Contains(x.WorkflowConfigurationId))
                    .ToList();
                var controlIds = controls.Select(x => x.Id).ToList();

                foreach (var updatedData in controls)
                {
                    var updatedEntity =
                        Mapper.Map<WorkflowControlModel, Model.Entities.Workflow.WorkflowControl>(updatedData);
                    MassageEntity(updatedEntity);
                    unitOfWork.WorkflowControlRepository.Save(updatedEntity);
                }

                #endregion

                actors = RetrieveSheetData(document, "Actor",
                        typeof(WorkflowActorModel), actorMembers)
                    .Select(x => (WorkflowActorModel)x)
                    .ToList();

                foreach (var updatedData in actors)
                {
                    var updatedEntity =
                        Mapper.Map<WorkflowActorModel, Model.Entities.Workflow.WorkflowActor>(updatedData);
                    MassageEntity(updatedEntity);
                    unitOfWork.WorkflowActorRepository.Save(updatedEntity);
                }

                parameters = RetrieveSheetData(document, "Parameter",
                        typeof(WorkflowParameterModel), parameterMembers)
                    .Select(x => (WorkflowParameterModel)x)
                    .ToList();

                foreach (var updatedData in parameters)
                {
                    var updatedEntity =
                        Mapper.Map<WorkflowParameterModel, Model.Entities.Workflow.WorkflowParameter>(updatedData);
                    MassageEntity(updatedEntity);
                    unitOfWork.WorkflowParameterRepository.Save(updatedEntity);
                }

                states = RetrieveSheetData(document, "State",
                        typeof(WorkflowStateModel), stateMembers)
                    .Select(x => (WorkflowStateModel)x)
                    .Where(x => configurationIds.Contains(x.WorkflowConfigurationId))
                    .ToList();
                var stateIds = states.Select(x => x.Id).ToList();

                foreach (var updatedData in states)
                {
                    var updatedEntity =
                        Mapper.Map<WorkflowStateModel, Model.Entities.Workflow.WorkflowState>(updatedData);
                    MassageEntity(updatedEntity);
                    unitOfWork.WorkflowStateRepository.Save(updatedEntity);
                }

                stateControls = RetrieveSheetData(document, "StateControl",
                        typeof(WorkflowStateControlModel), stateControlMembers)
                    .Select(x => (WorkflowStateControlModel)x)
                    .Where(x => stateIds.Contains(x.WorkflowStateId)
                                && controlIds.Contains(x.WorkflowControlId))
                    .ToList();

                foreach (var updatedData in stateControls)
                {
                    var updatedEntity =
                        Mapper.Map<WorkflowStateControlModel, Model.Entities.Workflow.WorkflowStateControl>(
                            updatedData);
                    MassageEntity(updatedEntity);
                    unitOfWork.WorkflowStateControlRepository.Save(updatedEntity);
                }

                var stateControlIds = stateControls.Select(x => x.Id).ToList();

                stateControlAuthorizes = RetrieveSheetData(document, "StateControlAuthorize",
                        typeof(WorkflowStateControlAuthorizeModel), stateControlAuthorizeMembers)
                    .Select(x => (WorkflowStateControlAuthorizeModel)x)
                    .Where(x => stateControlIds.Contains(x.WorkflowStateControlId))
                    .ToList();

                foreach (var updatedData in stateControlAuthorizes)
                {
                    var updatedEntity =
                        Mapper
                            .Map<WorkflowStateControlAuthorizeModel,
                                Model.Entities.Workflow.WorkflowStateControlAuthorize>(updatedData);
                    MassageEntity(updatedEntity);
                    unitOfWork.WorkflowStateControlAuthorizeRepository.Save(updatedEntity);
                }

                commands = RetrieveSheetData(document, "Command",
                        typeof(WorkflowStateCommandModel), commandMembers)
                    .Select(x => (WorkflowStateCommandModel)x)
                    .Where(x => stateIds.Contains(x.WorkflowStateId))
                    .ToList();

                foreach (var updatedData in commands)
                {
                    var updatedEntity =
                        Mapper.Map<WorkflowStateCommandModel, Model.Entities.Workflow.WorkflowStateCommand>(
                            updatedData);
                    MassageEntity(updatedEntity);
                    unitOfWork.WorkflowStateCommandRepository.Save(updatedEntity);
                }

                var commandIds = commands.Select(x => x.Id).ToList();

                commandAuthorizes = RetrieveSheetData(document, "CommandAuthorize",
                        typeof(WorkflowStateCommandAuthorizeModel), commandAuthorizeMembers)
                    .Select(x => (WorkflowStateCommandAuthorizeModel)x)
                    .Where(x => commandIds.Contains(x.WorkflowStateCommandId))
                    .ToList();

                foreach (var updatedData in commandAuthorizes)
                {
                    var updatedEntity =
                        Mapper
                            .Map<WorkflowStateCommandAuthorizeModel,
                                Model.Entities.Workflow.WorkflowStateCommandAuthorize>(updatedData);
                    MassageEntity(updatedEntity);
                    unitOfWork.WorkflowStateCommandAuthorizeRepository.Save(updatedEntity);
                }

                stateTasks = RetrieveSheetData(document, "StateTask",
                        typeof(WorkflowStateTaskModel), stateTaskMembers)
                    .Select(x => (WorkflowStateTaskModel)x)
                    .Where(x => stateIds.Contains(x.WorkflowStateId))
                    .ToList();
                var stateTaskIds = stateTasks.Select(x => x.Id).ToList();

                foreach (var updatedData in stateTasks)
                {
                    var updatedEntity =
                        Mapper.Map<WorkflowStateTaskModel, Model.Entities.Workflow.WorkflowStateTask>(updatedData);
                    MassageEntity(updatedEntity);
                    unitOfWork.WorkflowStateTaskRepository.Save(updatedEntity);
                }

                stateTaskAuthorizes = RetrieveSheetData(document, "StateTaskAuthorize",
                        typeof(WorkflowStateTaskAuthorizeModel), workflowStateTaskAuthorizeMembers)
                    .Select(x => (WorkflowStateTaskAuthorizeModel)x)
                    .Where(x => stateTaskIds.Contains(x.WorkflowStateTaskId))
                    .ToList();

                foreach (var updatedData in stateTaskAuthorizes)
                {
                    var updatedEntity =
                        Mapper.Map<WorkflowStateTaskAuthorizeModel, Model.Entities.Workflow.WorkflowStateTaskAuthorize>(
                            updatedData);
                    MassageEntity(updatedEntity);
                    unitOfWork.WorkflowStateTaskAuthorizeRepository.Save(updatedEntity);
                }



                stateEmails = RetrieveSheetData(document, "StateEmail",
                        typeof(WorkflowStateEmailModel), stateEmailMembers)
                    .Select(x => (WorkflowStateEmailModel)x)
                    .Where(x => stateIds.Contains(x.WorkflowStateId))
                    .ToList();

                foreach (var updatedData in stateEmails)
                {
                    var updatedEntity =
                        Mapper.Map<WorkflowStateEmailModel, Model.Entities.Workflow.WorkflowStateEmail>(updatedData);
                    MassageEntity(updatedEntity);
                    unitOfWork.WorkflowStateEmailRepository.Save(updatedEntity);
                }

                var stateEmailIds = stateEmails.Select(x => x.Id).ToList();

                stateEmailsAuthorize = RetrieveSheetData(document, "StateEmailAuthorize",
                        typeof(WorkflowStateEmailAuthorizeModel), stateEmailsAuthorizeMembers)
                    .Select(x => (WorkflowStateEmailAuthorizeModel)x)
                    .Where(x => stateEmailIds.Contains(x.WorkflowStateEmailId))
                    .ToList();

                foreach (var updatedData in stateEmailsAuthorize)
                {
                    var updatedEntity =
                        Mapper
                            .Map<WorkflowStateEmailAuthorizeModel, Model.Entities.Workflow.WorkflowStateEmailAuthorize>(
                                updatedData);
                    MassageEntity(updatedEntity);
                    unitOfWork.WorkflowStateEmailAuthorizeRepository.Save(updatedEntity);
                }
            }

            unitOfWork.SaveChanges();

        }

        private static IEnumerable<object> RetrieveSheetData(SpreadsheetDocument document, string sheetName,
            Type objectType, Dictionary<string, Type> memberTypes)
        {
            var workbookPart = document.WorkbookPart;
            if (workbookPart == null)
            {
                throw new ArgumentException("workbookPart is null");
            }

            var sheet = workbookPart.Workbook.Descendants<Sheet>().FirstOrDefault(s => s.Name == sheetName);
            if (sheet == null)
            {
                throw new ArgumentException("sheet(" + sheetName + ") is null");
            }

            var worksheetPart = (WorksheetPart)(workbookPart.GetPartById(sheet.Id));
            var rows = worksheetPart.Worksheet.Descendants<Row>().ToList();
            var rowCount = rows.Count;
            if (rowCount < 2)
            {
                return new List<object>();
            }

            var sharedStringTablePart = workbookPart.GetPartsOfType<SharedStringTablePart>().FirstOrDefault();

            var memberTypeMapping = memberTypes.ToList();

            var headerRow = rows[0];
            var headerCell = headerRow.Descendants<Cell>().ToList();

            var lstMemberNames = headerCell.Select(t => GetCellValue(t, sharedStringTablePart)).ToList();

            var results = new List<object>();
            for (var index = 1; index < rowCount; index++)
            {
                results.Add(RetrieveRowData(rows[index], objectType, memberTypeMapping, lstMemberNames, sharedStringTablePart));
            }

            return results;
        }

        private static object RetrieveRowData(OpenXmlElement row, Type objectType,
            IList<KeyValuePair<string, Type>> memberTypes, List<string> lstMemberNames, SharedStringTablePart sharedStringTablePart)
        {
            var instance = Activator.CreateInstance(objectType);
            var cells = row.Descendants<Cell>().ToList();
            for (var index = 0; index < cells.Count; index++)
            {
                var memberType = memberTypes.FirstOrDefault(t => t.Key == lstMemberNames[index]);
                var property = objectType.GetProperty(memberType.Key);
                var stringValue = GetCellValue(cells[index], sharedStringTablePart);
                object cellValue = null;
                if (memberType.Value == typeof(Guid))
                {
                    cellValue = new Guid(stringValue);
                }
                else if (memberType.Value == typeof(Guid?))
                {
                    cellValue = string.IsNullOrEmpty(stringValue) ? (Guid?)null : new Guid(stringValue);
                }
                else if (memberType.Value == typeof(string))
                {
                    cellValue = stringValue;
                }
                else if (memberType.Value == typeof(int))
                {
                    cellValue = int.Parse(stringValue);
                }
                else if (memberType.Value == typeof(bool))
                {
                    cellValue = bool.Parse(stringValue.ToLower());
                }
                else if (memberType.Value.IsEnum)
                {
                    Type enumType = EnumHelper.GetEnumType(memberType.Value.FullName);
                    var enumValue = GetEnumValue(enumType, stringValue);
                    property.SetValue(instance, enumValue, null);
                    continue;
                }

                property.SetValue(instance, cellValue, null);
            }

            return instance;
        }

        private static object GetEnumValue(Type type, string value)
        {
            return Enum.Parse(type, value);
        }

        private static string GetCellValue(CellType cell, SharedStringTablePart sharedStringTablePart)
        {
            if (cell == null)
            {
                return string.Empty;
            }

            var value = cell.InnerText;

            if (cell.DataType == null)
            {
                return value;
            }

            switch (cell.DataType.Value)
            {
                case CellValues.SharedString:
                    if (sharedStringTablePart == null)
                    {
                        return value;
                    }
                    value = sharedStringTablePart.SharedStringTable.ElementAt(int.Parse(value)).InnerText;
                    break;
                case CellValues.Boolean:
                    switch (value)
                    {
                        case "0":
                            value = "FALSE";
                            break;
                        case "1":
                            value = "TRUE";
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                    break;
                case CellValues.Number:
                    break;
                case CellValues.Error:
                    break;
                case CellValues.String:
                    break;
                case CellValues.InlineString:
                    break;
                case CellValues.Date:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return value;
        }
        private void InsertWorkflowConfigurationFlow(WorkflowConfigurationModel configuration)
        {
            unitOfWork.WorkflowConfigurationRepository.Add(new Model.Entities.Workflow.WorkflowConfiguration
            {
                Id = configuration.NewId,
                Name = configuration.Name,
                Description = configuration.Description,
            });

            foreach (var control in configuration.WorkflowControls)
            {
                InsertWorkflowControl(control, configuration.NewId);
            }

            foreach (var state in configuration.WorkflowStates)
            {
                InsertWorkflowState(state, configuration.NewId);

                foreach (var stateControl in state.WorkflowStateControls)
                {
                    InsertWorkflowStateControl(stateControl, state.NewId);

                    foreach (var stateControlAuthorize in stateControl.WorkflowStateControlAuthorizes)
                    {
                        InsertWorkflowStateControlAuthorize(stateControlAuthorize, stateControl.NewId);
                    }
                }

                foreach (var command in state.WorkflowStateCommands)
                {
                    InsertWorkflowStateCommand(command, state.NewId);

                    foreach (var commandAuthorize in command.WorkflowStateCommandAuthorizes)
                    {
                        InsertWorkflowStateCommandAuthorize(commandAuthorize, command.NewId);
                    }
                }

                foreach (var stateTask in state.WorkflowStateTasks)
                {
                    InsertWorkflowStateTask(stateTask, state.NewId);

                    foreach (var stateTaskAuthorize in stateTask.WorkflowStateTaskAuthorizes)
                    {
                        InsertWorkflowStateTaskAuthorize(stateTaskAuthorize, stateTask.NewId);
                    }
                }
            }
        }

        private void UpdateWorkflowConfigurationFlow(Model.Entities.Workflow.WorkflowConfiguration currentConfiguration,
            WorkflowConfigurationModel configuration)
        {
            // update currentConfiguration
            currentConfiguration.Name = configuration.Name;
            currentConfiguration.Description = configuration.Description;
            unitOfWork.WorkflowConfigurationRepository.Update(currentConfiguration);

            // delete all existed controls
            foreach (var existedControl in unitOfWork.WorkflowControlRepository
                .GetQuery()
                .Where(x => x.WorkflowConfigurationId == currentConfiguration.Id)
                .ToList())
            {
                unitOfWork.WorkflowControlRepository.Delete(existedControl);
            }

            // loop in new list of controls
            foreach (var control in configuration.WorkflowControls)
            {
                // add new control
                InsertWorkflowControl(control, currentConfiguration.Id);
            }

            // update reference data for existed states
            var changedStateIds = configuration.WorkflowStates
                .Join(unitOfWork.WorkflowStateRepository
                    .GetQuery()
                    .Where(x => x.WorkflowConfigurationId == currentConfiguration.Id),
                    model => model.InternalName,
                    state => state.InternalName,
                    (model, state) => new
                    {
                        OldId = model.NewId,
                        NewId = state.Id
                    })
                .ToDictionary(pair => pair.OldId, pair => pair.NewId);

            foreach (var key in changedStateIds.Keys.ToList())
            {
                foreach (var state in configuration.WorkflowStates)
                {
                    var changedStateId = key;
                    if (state.NewDefaultNextState != null && state.NewDefaultNextState.Value == changedStateId)
                    {
                        state.NewDefaultNextState = changedStateIds[key];
                    }

                    foreach (var command in state.WorkflowStateCommands.Where(x => x.NewNextStateId == changedStateId))
                    {
                        command.NewNextStateId = changedStateIds[key];
                    }
                }
            }

            // delete unmatched states
            var stateStatuses = configuration.WorkflowStates.Select(y => y.InternalName).ToList();
            var unmatchedStates = unitOfWork.WorkflowStateRepository
                .GetQuery()
                .Where(x => x.WorkflowConfigurationId == currentConfiguration.Id)
                .Where(x => !stateStatuses.Contains(x.InternalName))
                .ToList();
            foreach (var unmatchedState in unmatchedStates)
            {
                unitOfWork.WorkflowStateRepository.Delete(unmatchedState);
            }

            // loop in new list of states
            foreach (var state in configuration.WorkflowStates)
            {
                // check for currentState
                var currentState = unitOfWork.WorkflowStateRepository
                    .GetQuery()
                    .Where(x => x.WorkflowConfigurationId == currentConfiguration.Id)
                    .FirstOrDefault(x => x.InternalName == state.InternalName);
                if (currentState == null)
                {
                    InsertWorkflowStateFlow(state, currentConfiguration.Id);
                }
                else
                {
                    UpdateWorkflowStateFlow(state, currentState);
                }
            }
        }

        private void InsertWorkflowStateFlow(WorkflowStateModel state, Guid configurationId)
        {
            // add new state
            InsertWorkflowState(state, configurationId);

            // loop in new list of stateControls
            foreach (var stateControl in state.WorkflowStateControls)
            {
                // add new stateControls
                InsertWorkflowStateControl(stateControl, state.NewId);

                // loop in new list of stateControlAuthoriseRoles
                foreach (var stateControlAuthorize in stateControl.WorkflowStateControlAuthorizes)
                {
                    // add new stateControlAuthoriseRole
                    InsertWorkflowStateControlAuthorize(stateControlAuthorize, stateControl.NewId);
                }
            }

            // loop in new list of commands
            foreach (var command in state.WorkflowStateCommands)
            {
                // add new command
                InsertWorkflowStateCommand(command, state.NewId);

                // loop in new list of commandAuthorizes
                foreach (var commandAuthorize in command.WorkflowStateCommandAuthorizes)
                {
                    // add new commandAuthorize
                    InsertWorkflowStateCommandAuthorize(commandAuthorize, command.NewId);
                }
            }

            // loop in new list of stateTasks
            foreach (var stateTask in state.WorkflowStateTasks)
            {
                // add new stateTasks
                InsertWorkflowStateTask(stateTask, state.NewId);

                // loop in new list of stateTaskAuthorizes
                foreach (var stateTaskAuthorize in stateTask.WorkflowStateTaskAuthorizes)
                {
                    // add new stateTaskAuthorizes
                    InsertWorkflowStateTaskAuthorize(stateTaskAuthorize, stateTask.NewId);
                }
            }
        }

        private void UpdateWorkflowStateFlow(WorkflowStateModel state, Model.Entities.Workflow.WorkflowState currentState)
        {
            // update currentState
            currentState.DisplayName = state.DisplayName;
            currentState.InternalName = state.InternalName;
            currentState.CustomImplementation = state.CustomImplementation;
            unitOfWork.WorkflowStateRepository.Update(currentState);

            RenewStateControlFlow(state, currentState.Id);

            RenewCommandFlow(state, currentState.Id);

            UpdateStateTaskFlow(state, currentState.Id);
        }

        private void RenewStateControlFlow(WorkflowStateModel state, Guid currentStateId)
        {
            // delete all existed stateControls
            var existedStateControls = unitOfWork.WorkflowStateControlRepository
                .GetQuery()
                .Where(x => x.WorkflowStateId == currentStateId)
                .ToList();
            var existedStateControlIds = existedStateControls.Select(x => x.Id).ToList();
            foreach (var existedStateControl in existedStateControls)
            {
                unitOfWork.WorkflowStateControlRepository.Delete(existedStateControl);
            }

            // delete all existed stateControlAuthorizes
            var existedStateControlAuthorizes = unitOfWork.WorkflowStateControlAuthorizeRepository
                .GetQuery()
                .Where(x => existedStateControlIds.Contains(x.WorkflowStateControlId))
                .ToList();
            foreach (var existedStateControlAuthorize in existedStateControlAuthorizes)
            {
                unitOfWork.WorkflowStateControlAuthorizeRepository.Delete(existedStateControlAuthorize);
            }

            // loop in new list of stateControls
            foreach (var stateControl in state.WorkflowStateControls)
            {
                // add new stateControl
                InsertWorkflowStateControl(stateControl, currentStateId);

                // loop in new list of stateControlAuthorizes
                foreach (var stateControlAuthorize in stateControl.WorkflowStateControlAuthorizes)
                {
                    // add new stateControlAuthorize
                    InsertWorkflowStateControlAuthorize(stateControlAuthorize, stateControl.NewId);
                }
            }
        }

        private void RenewCommandFlow(WorkflowStateModel state, Guid currentStateId)
        {
            // delete all existed commands
            var existedCommands = unitOfWork.WorkflowStateCommandRepository
                .GetQuery()
                .Where(x => x.WorkflowStateId == currentStateId)
                .ToList();
            var existedCommandIds = existedCommands.Select(x => x.Id).ToList();
            foreach (var existedCommand in existedCommands)
            {
                unitOfWork.WorkflowStateCommandRepository.Delete(existedCommand);
            }

            // delete all existed commandAuthorizes
            var existedCommandAuthorizes = unitOfWork.WorkflowStateCommandAuthorizeRepository
                .GetQuery()
                .Where(x => existedCommandIds.Contains(x.WorkflowStateCommandId))
                .ToList();
            foreach (var existedCommandAuthorize in existedCommandAuthorizes)
            {
                unitOfWork.WorkflowStateCommandAuthorizeRepository.Delete(existedCommandAuthorize);
            }

            // loop in new list of commands
            foreach (var command in state.WorkflowStateCommands)
            {
                // add new command
                InsertWorkflowStateCommand(command, currentStateId);

                // loop in new list of commandAuthorizes
                foreach (var commandAuthorize in command.WorkflowStateCommandAuthorizes)
                {
                    // add new commandAuthorize
                    InsertWorkflowStateCommandAuthorize(commandAuthorize, command.NewId);
                }
            }
        }

        private void UpdateStateTaskFlow(WorkflowStateModel state, Guid currentStateId)
        {
            // delete unmatched stateTasks
            var stateTaskNames = state.WorkflowStateTasks.Select(y => y.Name).ToList();
            var unmatchedStateTasks = unitOfWork.WorkflowStateTaskRepository
                .GetQuery()
                .Where(x => x.WorkflowStateId == currentStateId)
                .Where(x => !stateTaskNames.Contains(x.Name))
                .ToList();
            foreach (var unmatchedStateTask in unmatchedStateTasks)
            {
                unitOfWork.WorkflowStateTaskRepository.Delete(unmatchedStateTask);
            }

            // delete all existed stateTaskAuthorizes
            var existedStateTaskAuthorizes = unitOfWork.WorkflowStateTaskRepository
                .GetQuery()
                .Where(x => x.WorkflowStateId == currentStateId)
                .Join(unitOfWork.WorkflowStateTaskAuthorizeRepository.GetQuery(),
                    stateTask => stateTask.Id,
                    stateTaskAuthorize => stateTaskAuthorize.WorkflowStateTaskId,
                    (stateTask, stateTaskAuthorize) => stateTaskAuthorize)
                .ToList();
            foreach (var existedStateTaskAuthorize in existedStateTaskAuthorizes)
            {
                unitOfWork.WorkflowStateTaskAuthorizeRepository.Delete(existedStateTaskAuthorize);
            }

            // loop in new list of stateTasks
            foreach (var stateTask in state.WorkflowStateTasks)
            {
                // check currentStateTask
                var currentStateTask = unitOfWork.WorkflowStateTaskRepository
                    .GetQuery()
                    .Where(x => x.WorkflowStateId == currentStateId)
                    .FirstOrDefault(x => x.Name == stateTask.Name);
                if (currentStateTask == null)
                {
                    // add new stateTask
                    InsertWorkflowStateTask(stateTask, currentStateId);

                    // loop in new list of stateTaskAuthorizes
                    foreach (var stateTaskAuthorize in stateTask.WorkflowStateTaskAuthorizes)
                    {
                        // add new stateTaskAuthorize
                        InsertWorkflowStateTaskAuthorize(stateTaskAuthorize, stateTask.NewId);
                    }
                }
                else
                {
                    // update currentStateTask
                    currentStateTask.Name = stateTask.Name;
                    currentStateTask.UrlForDetail = stateTask.UrlForDetail;
                    currentStateTask.RequiredAction = stateTask.RequiredAction;
                    currentStateTask.CustomImplementation = stateTask.CustomImplementation;
                    unitOfWork.WorkflowStateTaskRepository.Update(currentStateTask);

                    foreach (var stateTaskAuthorize in stateTask.WorkflowStateTaskAuthorizes)
                    {
                        // add new stateTaskAuthorize
                        InsertWorkflowStateTaskAuthorize(stateTaskAuthorize, currentStateTask.Id);
                    }
                }
            }
        }

        private void InsertWorkflowControl(WorkflowControlModel control, Guid configurationId)
        {
            unitOfWork.WorkflowControlRepository.Add(new Model.Entities.Workflow.WorkflowControl
            {
                Id = control.NewId,
                WorkflowConfigurationId = configurationId,
                Description = control.Description,
            });
        }

        private void InsertWorkflowState(WorkflowStateModel state, Guid configurationId)
        {
            unitOfWork.WorkflowStateRepository.Add(new Model.Entities.Workflow.WorkflowState
            {
                Id = state.NewId,
                WorkflowConfigurationId = configurationId,
                CustomImplementation = state.CustomImplementation,
            });
        }

        private void InsertWorkflowStateControl(WorkflowStateControlModel stateControl,
            Guid stateId)
        {
            unitOfWork.WorkflowStateControlRepository.Add(new Model.Entities.Workflow.WorkflowStateControl
            {
                Id = stateControl.NewId,
                WorkflowControlId = stateControl.NewWorkflowControlId,
                WorkflowStateId = stateId,
            });
        }

        private void InsertWorkflowStateControlAuthorize(
            WorkflowStateControlAuthorizeModel stateControlAuthorize, Guid stateControlId)
        {
            unitOfWork.WorkflowStateControlAuthorizeRepository.Add(new WorkflowStateControlAuthorize
            {
                Id = stateControlAuthorize.NewId,
                WorkflowStateControlId = stateControlId,
            });
        }

        private void InsertWorkflowStateCommand(WorkflowStateCommandModel command, Guid stateId)
        {
            unitOfWork.WorkflowStateCommandRepository.Add(new Model.Entities.Workflow.WorkflowStateCommand
            {
                Id = command.NewId,
                WorkflowStateId = stateId,
                NextStateId = command.NewNextStateId,
                CustomImplementation = command.CustomImplementation
            });
        }

        private void InsertWorkflowStateCommandAuthorize(
            WorkflowStateCommandAuthorizeModel commandAuthorize, Guid commandId)
        {
            unitOfWork.WorkflowStateCommandAuthorizeRepository.Add(new WorkflowStateCommandAuthorize
            {
                Id = commandAuthorize.NewId,
                WorkflowStateCommandId = commandId,
            });
        }

        private void InsertWorkflowStateTask(WorkflowStateTaskModel stateTask, Guid stateId)
        {
            unitOfWork.WorkflowStateTaskRepository.Add(new Model.Entities.Workflow.WorkflowStateTask
            {
                Id = stateTask.NewId,
                WorkflowStateId = stateId,
                Name = stateTask.Name,
                UrlForDetail = stateTask.UrlForDetail,
                RequiredAction = stateTask.RequiredAction,
                CustomImplementation = stateTask.CustomImplementation,
            });
        }

        private void InsertWorkflowStateTaskAuthorize(
            WorkflowStateTaskAuthorizeModel stateTaskAuthorize, Guid stateTaskId)
        {
            unitOfWork.WorkflowStateTaskAuthorizeRepository.Add(new WorkflowStateTaskAuthorize
            {
                Id = stateTaskAuthorize.NewId,
                WorkflowStateTaskId = stateTaskId,
            });
        }

        private void MassageEntity<T>(T entity) where T : EntityBase
        {
            entity.InsertedAt = DateTime.Now;
            entity.UpdatedAt = DateTime.Now;
            entity.InsertedById = _applicationSignInManager.CurrentUserId;
            entity.UpdatedById = _applicationSignInManager.CurrentUserId;
        }

        #endregion
    }
}