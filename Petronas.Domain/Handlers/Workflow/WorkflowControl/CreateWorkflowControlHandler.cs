using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowControl;
using Petronas.Domain.ViewModel.Workflow.WorkflowControl;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowControl
{
    public class CreateWorkflowControlHandler : BaseHandler, ICommandHandler<CreateWorkflowControlCommand, WorkflowControlViewModel>
    {
        public CreateWorkflowControlHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<WorkflowControlViewModel> ExecuteAsync(CreateWorkflowControlCommand request)
        {
            //validate
            var exist = await unitOfWork.WorkflowControlRepository.GetQuery()
                .AnyAsync(m => m.WorkflowConfigurationId == request.WorkflowConfigurationId &&
                               m.Name == request.Name);

            if (exist)
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow Control already exists.");

            var entity = new Model.Entities.Workflow.WorkflowControl
            {
                Name = request.Name,
                Description = request.Description,
                Type = request.Type,
                WorkflowConfigurationId = request.WorkflowConfigurationId
            };

            unitOfWork.WorkflowControlRepository.Add(entity);
            await unitOfWork.SaveChangesAsync();

            return new WorkflowControlViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Type = entity.Type,
                WorkflowConfigurationId = entity.WorkflowConfigurationId
                //TODO: need to update
            };
        }
    }
}
