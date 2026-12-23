using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowParameter;
using Petronas.Domain.ViewModel.Workflow.WorkflowParameter;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowParameter
{
    public class CreateWorkflowParameterHandler : BaseHandler, ICommandHandler<CreateWorkflowParameterCommand, WorkflowParameterViewModel>
    {
        public CreateWorkflowParameterHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<WorkflowParameterViewModel> ExecuteAsync(CreateWorkflowParameterCommand request)
        {
            //validate
            var exist = await unitOfWork.WorkflowParameterRepository.GetQuery()
                .AnyAsync(m => m.WorkflowConfigurationId == request.WorkflowConfigurationId &&
                               m.Name == request.Name);

            if (exist)
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow Parameter already exists.");

            var entity = new Model.Entities.Workflow.WorkflowParameter
            {
                //Id = request.Id,
                Name = request.Name,
                Description = request.Description,
                CustomImplementation = request.CustomImplementation,
                WorkflowConfigurationId = request.WorkflowConfigurationId
            };

            unitOfWork.WorkflowParameterRepository.Add(entity);
            await unitOfWork.SaveChangesAsync();

            return new WorkflowParameterViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                CustomImplementation = entity.CustomImplementation,
                WorkflowConfigurationId = entity.WorkflowConfigurationId
            };
        }
    }
}
