using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowActor;
using Petronas.Domain.ViewModel.Workflow.WorkflowActor;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;


namespace Petronas.Domain.Handlers.Workflow.WorkflowActor
{
    public class UpdateWorkflowActorHandler : BaseHandler, ICommandHandler<UpdateWorkflowActorCommand, WorkflowActorViewModel>
    {
        public UpdateWorkflowActorHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<WorkflowActorViewModel> ExecuteAsync(UpdateWorkflowActorCommand request)
        {
            var entity = await unitOfWork.WorkflowActorRepository.GetQuery().SingleOrDefaultAsync(i => i.Id == request.Id);

            if (entity == null)
            {
                return null;  //no entity found
            }

            //validate
            var exist = await unitOfWork.WorkflowActorRepository.GetQuery()
                .AnyAsync(m => m.WorkflowConfigurationId == entity.WorkflowConfigurationId
                               && m.Name == request.Name
                               && m.Id != request.Id);
            if (exist)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow Actor already exists.");
            }

            entity.Name = request.Name;
            entity.Description = request.Description;
            entity.IsFilterByMdEnterprise = request.IsFilterByMdEnterprise;
            entity.ParameterValue = request.ParameterValue;
            entity.CustomImplementation = request.CustomImplementation;
            entity.WorkflowConfigurationId = request.WorkflowConfigurationId;
            if (request.RoleId.HasValue && request.RoleId.Value != Guid.Empty)
            {
                entity.RoleId = request.RoleId;
            }

            unitOfWork.WorkflowActorRepository.Update(entity);
            await unitOfWork.SaveChangesAsync();

            var result = await unitOfWork.WorkflowActorRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(m => new WorkflowActorViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    RoleId = m.RoleId,
                    ParameterValue = m.ParameterValue,
                    CustomImplementation = m.CustomImplementation,
                    WorkflowConfigurationId = m.WorkflowConfigurationId
                })
                .FirstOrDefaultAsync();

            return result;
        }

    }
}
