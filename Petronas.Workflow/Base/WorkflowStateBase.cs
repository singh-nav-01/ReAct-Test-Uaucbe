using Autofac;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Model;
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
    public class WorkflowStateBase : InformationBase
    {
        #region FIELDS

        public WorkflowStateExecutionViewModel WorkflowState { get; set; }

        #endregion

        public WorkflowStateBase(IComponentContext container) : base(container)
        {
        }

        #region Virtual METHODS

        public virtual async Task<string> StateInvoked()
        {
            await StateExecution(WorkflowExecutionParam);

            PostStateExecution();
            await PostStateExecutionAsync();

            return Name;
        }

        protected virtual bool IsLogHistory()
        {
            return true;
        }

        protected virtual async Task StateExecution(WorkflowExecutionParam param)
        {
            if (WorkflowInstance.WorkflowStateId != WorkflowState.Id || await IsForceInvoke())
            {
                if (IsLogHistory())
                {
                    LogHistory();
                }

                UpdateWorkflowInstance();

                await GetActorList();
                await SendTasks(param);

                if (!WorkflowExecutionParam.IsIntegration)
                {
                    await SendEmails();
                }
            }
        }

        public virtual void PostStateExecution()
        {

        }

        public virtual async Task PostStateExecutionAsync()
        {

        }

        /// <summary>
        /// Should complete all task of current record or not
        /// </summary>
        /// <returns></returns>
        protected virtual bool ShouldCompleteTask()
        {
            return true;
        }

        protected virtual async Task<bool> IsForceInvoke()
        {
            return false;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// AnhTH8 updated: check CustomImplementation first then Actor later if both are configed
        /// </summary>
        /// <returns></returns>
        public async Task<WorkflowViewModel> GetStateInformation()
        {
            bool isInvalidEnterprise = false;
            if (WorkflowExecutionParam.UpdatingData != null
                && WorkflowExecutionParam.UpdatingData is ISingleEnterpriseBase)
            {
                Guid currentEnterpriseId = SignInManager.ListSelectedOpuIds.FirstOrDefault();
                isInvalidEnterprise = ((ISingleEnterpriseBase)WorkflowExecutionParam.UpdatingData).MDEnterpriseId != currentEnterpriseId;

                if (isInvalidEnterprise)
                {
                    return new WorkflowViewModel
                    {
                        CurrentState = WorkflowState.DisplayName,
                        DefaultMode = WorkflowState.DefaultMode
                    };
                }
            }

            //get list non custom implementation workflow commands
            var lstAvailableNonCustomImplementationCommands = await UnitOfWork.WorkflowStateRepository.GetQueryById(WorkflowState.Id)
                .SelectMany(m => m.WorkflowStateCommands
                    .Where(n => string.IsNullOrEmpty(n.CustomImplementation))
                    .Select(n => new
                    {
                        n.Id,
                        n.InternalName,
                        n.DisplayName,
                        n.Order,
                        n.ActionCustomScriptFunction,
                        n.VisibilityCustomScriptFunction,
                        WorkflowStateCommandAuthorizes = n.WorkflowStateCommandAuthorizes
                            .Where(p => p.WorkflowActor != null)
                            .Select(p => p.WorkflowActor)
                    }))
                .ToListAsync();

            var lstActorByNonCustomImplementationCommandControls = lstAvailableNonCustomImplementationCommands
                .SelectMany(m => m.WorkflowStateCommandAuthorizes
                    .Select(n => new
                    {
                        CommandControlId = m.Id,
                        WorkflowActor = n
                    }))
                .GroupBy(m => m.WorkflowActor)
                .Select(m => new
                {
                    Actor = m.Key,
                    Type = WorkflowType.StateCommand,
                    CommandControlIds = m.Select(n => n.CommandControlId)
                })
                .ToList();

            //get list workflow controls
            var lstAvailableNonCustomImplementationControls = await UnitOfWork.WorkflowStateRepository.GetQueryById(WorkflowState.Id)
                .SelectMany(m => m.WorkflowStateControls
                    .Where(n => string.IsNullOrEmpty(n.CustomImplementation))
                    .Select(n => new
                    {
                        n.Id,
                        WorkflowControlName = n.WorkflowControl.Name,
                        WorkflowControlType = n.WorkflowControl.Type,
                        n.AccessMode,
                        n.Order,
                        WorkflowStateCommandAuthorizes = n.WorkflowStateControlAuthorizes
                            .Where(p => p.WorkflowActor != null)
                            .Select(p => p.WorkflowActor)
                    }))
                .ToListAsync();

            var lstActorByNonCustomImplementationControls = lstAvailableNonCustomImplementationControls
                .SelectMany(m => m.WorkflowStateCommandAuthorizes
                    .Select(n => new
                    {
                        ControlId = m.Id,
                        WorkflowActor = n
                    }))
                .GroupBy(m => m.WorkflowActor)
                .Select(m => new
                {
                    Actor = m.Key,
                    Type = WorkflowType.StateControl,
                    CommandControlIds = m.Select(n => n.ControlId)
                })
                .ToList();

            lstActorByNonCustomImplementationCommandControls.AddRange(lstActorByNonCustomImplementationControls);

            var lstActorByListCommandControls = lstActorByNonCustomImplementationCommandControls
                .GroupBy(m => m.Actor)
                .Select(m => new
                {
                    Actor = m.Key,
                    Value = m.Select(n => new
                    {
                        n.Type,
                        n.CommandControlIds
                    })
                });

            //validate actor
            Dictionary<Guid, bool> checkedActors = new Dictionary<Guid, bool>();
            var lstCommandIds = new List<Guid>();
            var lstControlIds = new List<Guid>();
            foreach (var actorByListCommandControl in lstActorByListCommandControls)
            {
                // TODO: wait to refactor 
                var actorExecutionModel = new WorkflowActorExecutionViewModel
                {
                    RoleId = actorByListCommandControl.Actor.RoleId,
                    CustomImplementation = actorByListCommandControl.Actor.CustomImplementation,
                    IsFilterByMdEnterprise = actorByListCommandControl.Actor.IsFilterByMdEnterprise,
                    ParameterValue = actorByListCommandControl.Actor.ParameterValue,
                    Id = actorByListCommandControl.Actor.Id,
                };
                var actor = ResolveActor(actorExecutionModel);
                var isValid = await actor.IsAllowed();
                if (isValid)
                {
                    var lstCommandId = actorByListCommandControl.Value
                        .Where(m => m.Type == WorkflowType.StateCommand)
                        .SelectMany(m => m.CommandControlIds);
                    lstCommandIds.AddRange(lstCommandId);

                    var lstControlId = actorByListCommandControl.Value
                        .Where(m => m.Type == WorkflowType.StateControl)
                        .SelectMany(m => m.CommandControlIds);
                    lstControlIds.AddRange(lstControlId);
                }

                checkedActors.Add(actorByListCommandControl.Actor.Id, isValid);
            }

            //get list valid non custom implementation commands
            var lstCommands = lstAvailableNonCustomImplementationCommands
                .Where(m => lstCommandIds.Contains(m.Id))
                .Select(m => new WorkflowStateCommandCoreViewModel
                {
                    Id = m.Id,
                    InternalName = m.InternalName,
                    DisplayName = m.DisplayName,
                    Order = m.Order,
                    VisibilityCustomScriptFunction = m.VisibilityCustomScriptFunction,
                    ActionCustomScriptFunction = m.ActionCustomScriptFunction,
                    IsRemarkRequired = false //TODO: ThienDD3 - need to add this field to database
                })
                .ToList();

            //validate custom implementation commands
            var lstCustomImplementCommands = await UnitOfWork.WorkflowStateRepository.GetQueryById(WorkflowState.Id)
                .SelectMany(m => m.WorkflowStateCommands
                    .Where(n => !string.IsNullOrEmpty(n.CustomImplementation)))
                    .Select(t => new
                    {
                        t.Id,
                        t.NextStateId,
                        t.WorkflowTaskAction,
                        t.CustomImplementation,
                        t.InternalName,
                        t.DisplayName,
                        t.Order,
                        t.VisibilityCustomScriptFunction,
                        t.ActionCustomScriptFunction,
                        Actors = t.WorkflowStateCommandAuthorizes.Select(p => p.WorkflowActor),
                    })
                .ToListAsync();


            foreach (var customImplementCommand in lstCustomImplementCommands)
            {
                var commandExecutionModel = new WorkflowStateCommandExecutionViewModel()
                {
                    NextStateId = customImplementCommand.NextStateId,
                    WorkflowTaskAction = customImplementCommand.WorkflowTaskAction,
                    CustomImplementation = customImplementCommand.CustomImplementation
                };
                var command = ResolveStateCommand(commandExecutionModel);
                // Check custom implemention first
                var isValidCommand = await command.AllowedCommand();
                if (isValidCommand)
                {
                    // If custom implementation valid, then check actor if have any
                    // Default is true in case no actor in command
                    bool isValidActor = true;
                    foreach (var actor in customImplementCommand.Actors)
                    {
                        // If command has actor, the following code will dertimine whether it valid or not
                        if (checkedActors.ContainsKey(actor.Id))
                        {
                            isValidActor = checkedActors[actor.Id];
                        }
                        else
                        {
                            var actorExecutionModel = new WorkflowActorExecutionViewModel
                            {
                                RoleId = actor.RoleId,
                                CustomImplementation = actor.CustomImplementation,
                                ParameterValue = actor.ParameterValue,
                                Id = actor.Id,
                            };

                            var resolveActor = ResolveActor(actorExecutionModel);
                            isValidActor = await resolveActor.IsAllowed();
                            checkedActors.Add(actor.Id, isValidActor);
                        }
                        // If found valid actor , no need to check other actor
                        if (isValidActor) break;
                    }

                    // If actor is valid ( default is true when no actor )
                    if (isValidActor)
                    {
                        lstCommands.Add(new WorkflowStateCommandCoreViewModel
                        {
                            Id = customImplementCommand.Id,
                            InternalName = customImplementCommand.InternalName,
                            DisplayName = customImplementCommand.DisplayName,
                            Order = customImplementCommand.Order,
                            VisibilityCustomScriptFunction = customImplementCommand.VisibilityCustomScriptFunction,
                            ActionCustomScriptFunction = customImplementCommand.ActionCustomScriptFunction,
                            IsRemarkRequired = false //TODO: ThienDD3 - need to add this field to database
                        });
                    }
                }
            }

            //get list valid non custom implementation controls
            var lstControls = lstAvailableNonCustomImplementationControls
                .Where(m => lstControlIds.Contains(m.Id))
                .OrderBy(m => m.Order)
                .Select(m => new WorkflowControlCoreViewModel
                {
                    Id = m.Id,
                    Name = m.WorkflowControlName,
                    Type = m.WorkflowControlType,
                    AccessMode = m.AccessMode,
                    Order = m.Order
                })
                .ToList();

            //validate custom implementation controls
            var lstCustomImplementControls = await UnitOfWork.WorkflowStateRepository.GetQueryById(WorkflowState.Id)
                .SelectMany(m => m.WorkflowStateControls
                    .Where(n => !string.IsNullOrEmpty(n.CustomImplementation)))
                    .Select(t => new
                    {
                        t.Id,
                        t.WorkflowControl.Name,
                        t.WorkflowControl.Type,
                        t.AccessMode,
                        t.Order,
                        t.CustomImplementation,
                        Actors = t.WorkflowStateControlAuthorizes.Select(a => a.WorkflowActor),
                    })
                .ToListAsync();

            foreach (var customImplementControl in lstCustomImplementControls)
            {
                var commandExecutionModel = new WorkflowStateControlExecutionViewModel
                {
                    CustomImplementation = customImplementControl.CustomImplementation
                };
                var control = ResolveStateControl(commandExecutionModel);
                var isValidControl = await control.IsAllowed();
                if (isValidControl)
                {
                    // If custom implementation valid, then check actor if have any
                    // Default is true in case no actor in command
                    bool isValidActor = true;
                    foreach (var actor in customImplementControl.Actors)
                    {
                        // If command has actor, the following code will dertimine whether it valid or not
                        if (checkedActors.ContainsKey(actor.Id))
                        {
                            isValidActor = checkedActors[actor.Id];
                        }
                        else
                        {
                            var actorExecutionModel = new WorkflowActorExecutionViewModel
                            {
                                RoleId = actor.RoleId,
                                CustomImplementation = actor.CustomImplementation,
                                ParameterValue = actor.ParameterValue,
                                Id = actor.Id,
                            };

                            var resolveActor = ResolveActor(actorExecutionModel);
                            isValidActor = await resolveActor.IsAllowed();
                            checkedActors.Add(actor.Id, isValidActor);
                        }
                        // If found valid actor , no need to check other actor
                        if (isValidActor) break;
                    }

                    if (isValidActor)
                    {
                        lstControls.Add(new WorkflowControlCoreViewModel
                        {
                            Id = customImplementControl.Id,
                            Name = customImplementControl.Name,
                            Type = customImplementControl.Type,
                            AccessMode = customImplementControl.AccessMode,
                            Order = customImplementControl.Order
                        });
                    }
                }
            }

            var controlGrp = lstControls.GroupBy(x => x.Name).Select(x => new { WfControlName = x.Key, Total = x.Count() }).Where(x => x.Total > 1).ToList();
            foreach (var item in controlGrp)
            {
                var removeHidden = lstControls.Where(x => x.Name == item.WfControlName && x.AccessMode != WorkflowControlAccessMode.Hidden).OrderByDescending(x => x.Order).ToList();
                var hiddenControls = lstControls.Where(x => x.Name == item.WfControlName && x.AccessMode == WorkflowControlAccessMode.Hidden).OrderByDescending(x => x.Order).ToList();
                if (removeHidden.Count > 0 && hiddenControls.Count > 0 && removeHidden[0].Order > hiddenControls[0].Order)
                {
                    foreach (var hiddenControl in hiddenControls)
                    {
                        lstControls.Remove(hiddenControl);
                    }
                }
            }

            //return workflow view model
            return new WorkflowViewModel
            {
                CurrentState = WorkflowState.DisplayName,
                Commands = lstCommands.OrderBy(m => m.Order).ToList(),
                Controls = lstControls
            };
        }

        #endregion

        #region Private Methods
        private void LogHistory()
        {
            var param = WorkflowExecutionParam;
            var repository = UnitOfWork.WorkflowHistoryRepository;
            WorkflowHistory history = new WorkflowHistory()
            {
                Id = Guid.NewGuid(),
                RecordId = RecordId,
                FromState = WorkflowInstance.WorkflowStateId == Guid.Empty ? string.Empty : WorkflowInstance.WorkflowState.DisplayName,
                ToState = WorkflowState.DisplayName,
                CommandExecuted = param.CommandTriggered,
                Remark = param.UserRemark,
                WorkflowName = WorkflowInstance.WorkflowState != null ? WorkflowInstance.WorkflowState.WorkflowConfiguration.Name : string.Empty,
                ReferenceNumber = param.ReferenceNo
            };
            repository.Add(history);
        }

        private void UpdateWorkflowInstance()
        {
            if (WorkflowInstance.WorkflowStateId == Guid.Empty)
            {
                UnitOfWork.WorkflowInstanceRepository.Add(WorkflowInstance);
            }
            else
            {
                UnitOfWork.WorkflowInstanceRepository.Update(WorkflowInstance);
            }
            WorkflowInstance.WorkflowStateId = WorkflowState.Id;
        }

        private async Task SendTasks(WorkflowExecutionParam param = null)
        {
            var lstTaskExecutions = UnitOfWork.WorkflowStateTaskRepository
                .GetQuery(m => m.WorkflowStateId == WorkflowState.Id)
                .Select(t => new WorkflowTaskExecutionViewModel()
                {
                    CustomImplementation = t.CustomImplementation,
                    WorkflowStateDisplayName = WorkflowState.DisplayName,
                    RequiredAction = t.RequiredAction,
                    UrlForDetail = t.UrlForDetail,
                    Actors = t.WorkflowStateTaskAuthorizes.Select(ta => ta.WorkflowActor).Select(a =>
                        new WorkflowActorExecutionViewModel()
                        {
                            RoleId = a.RoleId,
                            Id = a.Id,
                            CustomImplementation = a.CustomImplementation,
                            ParameterValue = a.ParameterValue
                        }).ToList()
                })
                .ToList();


            if (lstTaskExecutions.Any())
            {
                foreach (WorkflowTaskExecutionViewModel taskModel in lstTaskExecutions)
                {
                    var task = ResolveTask(taskModel);
                    bool isSend = task.IsSendTask();
                    if (isSend)
                    {
                        await task.SendTask(param);
                    }
                }
            }
        }

        private async Task SendEmails()
        {
            var lstEmailExecutions = UnitOfWork.WorkflowStateEmailRepository
                .GetQuery(m => m.WorkflowStateId == WorkflowState.Id)
                .Select(t => new WorkflowEmailExecutionViewModel()
                {
                    EmailTemplateName = t.EmailTemplate != null ? t.EmailTemplate.Name : string.Empty,
                    CustomImplementation = t.CustomImplementation,
                    Body = t.Body,
                    Subject = t.Subject,
                    EmailTemplateId = t.EmailTemplateId,
                    Actors = t.WorkflowStateEmailAuthorizes.Select(a => new WorkflowActorExecutionViewModel()
                    {
                        CustomImplementation = a.WorkflowActor.CustomImplementation,
                        Type = a.Type,
                        RoleId = a.WorkflowActor.RoleId,
                        Id = a.WorkflowActorId,
                        ParameterValue = a.WorkflowActor.ParameterValue
                    }).ToList()
                })
                .ToList();


            if (lstEmailExecutions.Any())
            {
                foreach (WorkflowEmailExecutionViewModel emailModel in lstEmailExecutions)
                {
                    var email = ResolveEmail(emailModel);
                    bool isSend = await email.IsSendEmail();
                    if (isSend)
                    {
                        await email.SendEmail();
                    }
                }
            }
        }

        public WorkflowTaskBase ResolveTask(WorkflowTaskExecutionViewModel task)
        {
            WorkflowTaskBase retVal;
            if (!string.IsNullOrEmpty(task.CustomImplementation))
            {
                if (ComponentContext.IsRegisteredWithKey<WorkflowTaskBase>(task.CustomImplementation))
                {
                    retVal = ComponentContext.ResolveNamed<WorkflowTaskBase>(task.CustomImplementation

                    );
                }
                else
                {
                    retVal = new WorkflowTaskBase(ComponentContext);
                }
            }
            else
            {
                retVal = new WorkflowTaskBase(ComponentContext);
            }
            retVal.WorkflowStateTask = task;
            retVal.WorkflowInstance = WorkflowInstance;
            retVal.WorkflowExecutionParam = WorkflowExecutionParam;
            return retVal;
        }

        public WorkflowEmailBase ResolveEmail(WorkflowEmailExecutionViewModel email)
        {
            WorkflowEmailBase retVal;
            if (!string.IsNullOrEmpty(email.CustomImplementation))
            {
                if (ComponentContext.IsRegisteredWithKey<WorkflowEmailBase>(email.CustomImplementation))
                {
                    retVal = ComponentContext.ResolveNamed<WorkflowEmailBase>(email.CustomImplementation

                    );
                }
                else
                {
                    retVal = new WorkflowEmailBase(ComponentContext);
                }
            }
            else
            {
                retVal = new WorkflowEmailBase(ComponentContext);
            }
            retVal.WorkflowStateEmail = email;
            retVal.WorkflowInstance = WorkflowInstance;
            retVal.WorkflowExecutionParam = WorkflowExecutionParam;
            return retVal;
        }

        private async Task GetActorList()
        {
            var actorList = new List<WorkflowActorExecutionViewModel>();

            //lstActorForEmail
            var lstActorForEmail = await UnitOfWork.WorkflowStateEmailRepository
                .GetQuery(m => m.WorkflowStateId == WorkflowState.Id)
                .SelectMany(t => t.WorkflowStateEmailAuthorizes)
                .Select(t => t.WorkflowActor).Where(t => t != null)
                .Select(t => new WorkflowActorExecutionViewModel
                {
                    RoleId = t.RoleId,
                    CustomImplementation = t.CustomImplementation,
                    ParameterValue = t.ParameterValue,
                    Id = t.Id
                })
                .ToListAsync();
            actorList.AddRange(lstActorForEmail);

            //lstActorForTask
            var lstActorForTask = await UnitOfWork.WorkflowStateTaskRepository
                .GetQuery(m => m.WorkflowStateId == WorkflowState.Id)
                .SelectMany(t => t.WorkflowStateTaskAuthorizes)
                .Select(t => t.WorkflowActor).Where(t => t != null).Select(t => new WorkflowActorExecutionViewModel
                {
                    RoleId = t.RoleId,
                    CustomImplementation = t.CustomImplementation,
                    ParameterValue = t.ParameterValue,
                    Id = t.Id
                })
                .ToListAsync();

            actorList.AddRange(lstActorForTask);

            var actorDic = new Dictionary<Guid, List<Guid>>();
            foreach (var actor in actorList.GroupBy(t => t.Id).Select(t => t.FirstOrDefault()))
            {
                actorDic.Add(actor.Id, await ResolveActor(actor).ListAllUserId());
            }
            WorkflowExecutionParam.ActorDictionary = actorDic;
        }

        #endregion
    }
}
