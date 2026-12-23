using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowConfiguration;
using Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowConfiguration
{
    public class CreateWorkflowConfigurationHandler : BaseHandler, ICommandHandler<CreateWorkflowConfigurationCommand, WorkflowConfigurationViewModel>
    {
        public CreateWorkflowConfigurationHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<WorkflowConfigurationViewModel> ExecuteAsync(CreateWorkflowConfigurationCommand request)
        {
            var repository = unitOfWork.WorkflowConfigurationRepository;
            // validate
            var exist = await repository.GetQuery().AnyAsync(x => x.Name == request.Name);
            if (exist)
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow Configuration already exists.");


            var entity = new Model.Entities.Workflow.WorkflowConfiguration
            {
                Name = request.Name,
                Description = request.Description
            };

            unitOfWork.WorkflowConfigurationRepository.Add(entity);
            await unitOfWork.SaveChangesAsync();

            return new WorkflowConfigurationViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description
            };
        }
    }
}
