using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowState;
using Petronas.Domain.ViewModel.Workflow.WorkflowState;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowState
{
    public class CreateWorkflowStateHandler : BaseHandler, ICommandHandler<CreateWorkflowStateCommand, WorkflowStateViewModel>
    {
        public CreateWorkflowStateHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<WorkflowStateViewModel> ExecuteAsync(CreateWorkflowStateCommand request)
        {
            //validate
            var exist = await unitOfWork.WorkflowStateRepository.GetQuery()
                .AnyAsync(m => m.WorkflowConfigurationId == request.WorkflowConfigurationId &&
                               m.InternalName == request.InternalName);

            if (exist)
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow State already exists.");

            //validate
            var existBeginState = await unitOfWork.WorkflowStateRepository.GetQuery()
                .AnyAsync(m => m.WorkflowConfigurationId == request.WorkflowConfigurationId && m.IsBegin && request.IsBegin);

            if (existBeginState)
                throw new ArgumentException(Constant.ErrorFromServer + "Begin State already exists.");

            var entity = new Model.Entities.Workflow.WorkflowState
            {
                Id = request.Id,
                InternalName = request.InternalName,
                DisplayName = request.DisplayName,
                Order = request.Order,
                IsBegin = request.IsBegin,
                CustomImplementation = request.CustomImplementation,
                WorkflowConfigurationId = request.WorkflowConfigurationId
            };

            unitOfWork.WorkflowStateRepository.Add(entity);
            await unitOfWork.SaveChangesAsync();

            return new WorkflowStateViewModel
            {
                Id = entity.Id,
                InternalName = entity.InternalName,
                DisplayName = entity.DisplayName,
                Order = entity.Order,
                IsBegin = entity.IsBegin,
                CustomImplementation = entity.CustomImplementation,
                WorkflowConfigurationId = entity.WorkflowConfigurationId
            };
        }
    }
}
