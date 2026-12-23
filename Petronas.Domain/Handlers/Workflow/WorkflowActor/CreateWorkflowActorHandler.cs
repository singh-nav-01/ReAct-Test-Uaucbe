using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowActor;
using Petronas.Domain.ViewModel.Workflow.WorkflowActor;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowActor
{
    public class CreateWorkflowActorHandler : BaseHandler, ICommandHandler<CreateWorkflowActorCommand, WorkflowActorViewModel>
    {
        public CreateWorkflowActorHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<WorkflowActorViewModel> ExecuteAsync(CreateWorkflowActorCommand request)
        {
            //validate
            var exist = await unitOfWork.WorkflowActorRepository.GetQuery()
                .AnyAsync(m => m.WorkflowConfigurationId == request.WorkflowConfigurationId &&
                               m.Name == request.Name);

            if (exist)
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow Actor already exists.");

            var entity = new Model.Entities.Workflow.WorkflowActor
            {
                //Id = request.Id,
                Name = request.Name,
                Description = request.Description,

                ParameterValue = request.ParameterValue,
                CustomImplementation = request.CustomImplementation,
                WorkflowConfigurationId = request.WorkflowConfigurationId,
                IsFilterByMdEnterprise = request.IsFilterByMdEnterprise
            };
            if (request.RoleId.HasValue && request.RoleId.Value != Guid.Empty)
            {
                entity.RoleId = request.RoleId;
            }

            unitOfWork.WorkflowActorRepository.Add(entity);
            await unitOfWork.SaveChangesAsync();

            return new WorkflowActorViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                RoleId = entity.RoleId,
                ParameterValue = entity.ParameterValue,
                IsFilterByMdEnterprise = entity.IsFilterByMdEnterprise,
                CustomImplementation = entity.CustomImplementation,
                WorkflowConfigurationId = entity.WorkflowConfigurationId
            };
        }
    }
}
