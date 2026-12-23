using Autofac;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Model.Entities.Workflow;
using Petronas.Workflow.Model;
using Petronas.Workflow.Model.ExecutionViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.Base
{
    public class InformationBase
    {
        #region Properties

        public string Name { get; set; }

        protected Guid RecordId
        {
            get
            {
                if (WorkflowExecutionParam != null)
                {
                    return WorkflowExecutionParam.RecordId;
                }
                else if (WorkflowInstance != null)
                {
                    return WorkflowInstance.RecordId;
                }
                else return Guid.NewGuid();
            }
        }

        public WorkflowInstance WorkflowInstance { get; set; }

        protected readonly IComponentContext ComponentContext;

        private IPetronasUnitOfWork _unitOfWork;
        protected IPetronasUnitOfWork UnitOfWork
        {
            get
            {
                if (_unitOfWork == null)
                {
                    _unitOfWork = ComponentContext.ResolveOptional<IPetronasUnitOfWork>();
                }
                return _unitOfWork;
            }
        }

        private IStorageUnitOfWork _storageUnitOfWork;
        protected IStorageUnitOfWork StorageUnitOfWork
        {
            get
            {
                if (_storageUnitOfWork == null)
                {
                    _storageUnitOfWork = ComponentContext.ResolveOptional<IStorageUnitOfWork>();
                }
                return _storageUnitOfWork;
            }
        }

        private IApplicationSignInManager _signInManager;
        protected IApplicationSignInManager SignInManager
        {
            get
            {
                if (_signInManager == null)
                {
                    _signInManager = ComponentContext.ResolveOptional<IApplicationSignInManager>();
                }
                return _signInManager;
            }
        }

        private List<Guid> _currentUserRoleIds = null;
        protected List<Guid> CurrentUserRoleIds
        {
            get
            {
                if (_currentUserRoleIds == null)
                {
                    _currentUserRoleIds = SignInManager.CurrentUser.ListUserRoleIds.ToList();
                }
                return _currentUserRoleIds;
            }
        }

        public WorkflowExecutionParam WorkflowExecutionParam { get; set; }

        public InformationBase(IComponentContext container)
        {
            ComponentContext = container;
        }

        #endregion

        #region Protected Methods - Resolve Custom Implementation

        protected async Task<object> ResolveParam(string parameterCustomImplementation)
        {
            WorkflowParamBase retVal = null;
            if (!string.IsNullOrEmpty(parameterCustomImplementation))
            {
                if (ComponentContext.IsRegisteredWithKey<WorkflowParamBase>(parameterCustomImplementation))
                {
                    retVal = ComponentContext.ResolveNamed<WorkflowParamBase>(parameterCustomImplementation);
                }
                else
                {
                    retVal = new WorkflowParamBase(ComponentContext);
                }
            }
            else
            {
                retVal = new WorkflowParamBase(ComponentContext);
            }
            retVal.WorkflowInstance = WorkflowInstance;
            retVal.WorkflowExecutionParam = WorkflowExecutionParam;
            var model = await retVal.DataModel();
            return model;
        }

        protected WorkflowActorBase ResolveActor(WorkflowActorExecutionViewModel actor)
        {
            WorkflowActorBase retVal = null;
            if (!string.IsNullOrEmpty(actor.CustomImplementation))
            {
                if (ComponentContext.IsRegisteredWithKey<WorkflowActorBase>(actor.CustomImplementation))
                {
                    retVal = ComponentContext.ResolveNamed<WorkflowActorBase>(actor.CustomImplementation);
                }
                else
                {
                    retVal = new WorkflowActorBase(ComponentContext);
                }
            }
            else
            {
                retVal = new WorkflowActorBase(ComponentContext);
            }
            retVal.Actor = actor;
            retVal.WorkflowInstance = WorkflowInstance;
            retVal.WorkflowExecutionParam = WorkflowExecutionParam;
            return retVal;
        }

        protected WorkflowStateBase ResolveState(WorkflowStateExecutionViewModel state)
        {
            WorkflowStateBase retVal = null;

            if (!string.IsNullOrEmpty(state.CustomImplementation))
            {
                if (ComponentContext.IsRegisteredWithKey<WorkflowStateBase>(state.CustomImplementation))
                {
                    retVal = ComponentContext.ResolveNamed<WorkflowStateBase>(state.CustomImplementation);
                }
                else
                {
                    retVal = new WorkflowStateBase(ComponentContext);
                }
            }
            else
            {
                retVal = new WorkflowStateBase(ComponentContext);
            }

            retVal.WorkflowState = state;
            retVal.WorkflowInstance = WorkflowInstance;
            retVal.WorkflowExecutionParam = WorkflowExecutionParam;

            return retVal;
        }

        protected WorkflowStateCommandBase ResolveStateCommand(WorkflowStateCommandExecutionViewModel command)
        {
            WorkflowStateCommandBase retVal = null;

            if (!string.IsNullOrEmpty(command.CustomImplementation))
            {
                if (ComponentContext.IsRegisteredWithKey<WorkflowStateCommandBase>(command.CustomImplementation))
                {
                    retVal = ComponentContext.ResolveNamed<WorkflowStateCommandBase>(command.CustomImplementation);
                }
                else
                {
                    retVal = new WorkflowStateCommandBase(ComponentContext);
                }
            }
            else
            {
                retVal = new WorkflowStateCommandBase(ComponentContext);
            }

            retVal.Command = command;
            retVal.WorkflowInstance = WorkflowInstance;
            retVal.WorkflowExecutionParam = WorkflowExecutionParam;

            return retVal;
        }

        protected WorkflowControlBase ResolveStateControl(WorkflowStateControlExecutionViewModel control)
        {
            WorkflowControlBase retVal = null;

            if (!string.IsNullOrEmpty(control.CustomImplementation))
            {
                if (ComponentContext.IsRegisteredWithKey<WorkflowControlBase>(control.CustomImplementation))
                {
                    retVal = ComponentContext.ResolveNamed<WorkflowControlBase>(control.CustomImplementation);
                }
                else
                {
                    retVal = new WorkflowControlBase(ComponentContext);
                }
            }
            else
            {
                retVal = new WorkflowControlBase(ComponentContext);
            }

            retVal.Control = control;
            retVal.WorkflowInstance = WorkflowInstance;
            retVal.WorkflowExecutionParam = WorkflowExecutionParam;

            return retVal;
        }

        #endregion

        #region Protected Methods - Other

        protected static object GetPropValue(object src, string propName)
        {
            try
            {
                if (src == null)
                    return string.Empty;

                return src.GetType().GetProperty(propName) != null
                    ? src.GetType().GetProperty(propName).GetValue(src, null)
                    : string.Empty;
            }
            catch
            {
                return null;
            }
        }

        protected string ReplaceByParam(string original)
        {
            foreach (var paramName in WorkflowExecutionParam.ParamDatas.Select(t => t.Key))
            {
                var paramNameToFind = string.Format("[{0}.", paramName);
                string[] stringSeparators = new string[] { paramNameToFind };
                var countProps = original.Split(stringSeparators, StringSplitOptions.None).Length;

                for (var i = 1; i < countProps; i++)
                {
                    var indexStart = original.IndexOf(paramNameToFind);
                    if (indexStart < 0) break;
                    var nearestSpace = original.IndexOf("]", indexStart);
                    var paramConfig = original.Substring(indexStart + 1, (nearestSpace - 1) - (indexStart));
                    original = original.Replace("[" + paramConfig + "]",
                        GetPropValue(WorkflowExecutionParam.ParamDatas[paramName], paramConfig.Split('.')[1]).ToString());
                }

            }
            return original;
        }

        #endregion
    }
}
