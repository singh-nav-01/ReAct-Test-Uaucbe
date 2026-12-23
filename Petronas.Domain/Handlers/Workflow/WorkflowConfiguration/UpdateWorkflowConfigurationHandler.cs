using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowConfiguration;
using Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowConfiguration
{
    public class UpdateWorkflowConfigurationHandler : BaseHandler, ICommandHandler<UpdateWorkflowConfigurationCommand, WorkflowConfigurationViewModel>
    {
        public UpdateWorkflowConfigurationHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<WorkflowConfigurationViewModel> ExecuteAsync(UpdateWorkflowConfigurationCommand request)
        {

            var repository = unitOfWork.WorkflowConfigurationRepository;

            //// validate
            var exist = await repository.GetQuery().AnyAsync(x => x.Name == request.Name && x.Id != request.Id);
            if (exist)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow Configuration already exists.");
            }

            var entity = await unitOfWork.WorkflowConfigurationRepository.GetQuery().SingleOrDefaultAsync(i => i.Id == request.Id);

            if (entity == null)
            {
                return null;  //no entity found
            }

            entity.Name = request.Name;
            entity.Description = request.Description;

            unitOfWork.WorkflowConfigurationRepository.Update(entity);
            await unitOfWork.SaveChangesAsync();

            var result = await unitOfWork.WorkflowConfigurationRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(wflc => new WorkflowConfigurationViewModel
                {
                    Id = wflc.Id,
                    Name = wflc.Name

                })
                .FirstOrDefaultAsync();

            return result;
        }

    }
}
