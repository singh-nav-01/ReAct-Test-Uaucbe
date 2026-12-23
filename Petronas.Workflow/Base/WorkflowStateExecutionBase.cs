using Autofac;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Model.Entities.Workflow;
using Petronas.Workflow.Model;

namespace Petronas.Workflow.Base
{
    public class WorkflowStateExecutionBase
    {
        protected readonly IPetronasUnitOfWork UnitOfWork;
        protected readonly PetronasUserManager UserManager;
        protected readonly IUserIdentity CurrentUser;
        private readonly IComponentContext _container;

        private WorkflowStateCommand _command;
        private WorkflowState _state;

        protected WorkflowStateExecutionBase(IComponentContext container, IPetronasUnitOfWork unitOfWork, PetronasUserManager userManager, IUserIdentity currentUser)
        {
            UnitOfWork = unitOfWork;
            UserManager = userManager;
            CurrentUser = currentUser;
            _container = container;
        }

        public void InIt(WorkflowExecutionParam param)
        {
            if (param.CommandId.HasValue)
            {
                _command = UnitOfWork.WorkflowStateCommandRepository.GetById(param.CommandId.Value);
                if (_command != null)
                {
                    _state = _command.WorkflowState;
                }
            }
            else if (param.StateId.HasValue)
                _state = UnitOfWork.WorkflowStateRepository.GetById(param.StateId.Value);
        }

        public void StateInvoke()
        {

        }

        private WorkflowStateCommandBase ResolveCommand()
        {
            WorkflowStateCommandBase retVal = null;

            if (!string.IsNullOrEmpty(_command.CustomImplementation))
            {
                if (_container.IsRegisteredWithKey<WorkflowStateCommandBase>(_command.CustomImplementation))
                {
                    retVal = _container.ResolveNamed<WorkflowStateCommandBase>(_command.CustomImplementation);
                }
                else
                {
                    retVal = _container.ResolveNamed<WorkflowStateCommandBase>("iP.Products.Domains.Common.WorkflowImplementation.Base.DefaultWorkflowCommandAction");
                }
            }
            else
            {
                retVal = _container.ResolveNamed<WorkflowStateCommandBase>("iP.Products.Domains.Common.WorkflowImplementation.Base.DefaultWorkflowCommandAction");
            }


            return retVal;
        }
    }
}
