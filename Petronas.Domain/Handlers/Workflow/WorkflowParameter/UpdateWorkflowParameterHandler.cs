using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowParameter;
using Petronas.Domain.ViewModel.Workflow.WorkflowParameter;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;


namespace Petronas.Domain.Handlers.Workflow.WorkflowParameter
{
    public class UpdateWorkflowParameterHandler : BaseHandler, ICommandHandler<UpdateWorkflowParameterCommand, WorkflowParameterViewModel>
    {
        public UpdateWorkflowParameterHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<WorkflowParameterViewModel> ExecuteAsync(UpdateWorkflowParameterCommand request)
        {
            var entity = await unitOfWork.WorkflowParameterRepository.GetQuery().SingleOrDefaultAsync(i => i.Id == request.Id);

            if (entity == null)
            {
                return null;  //no entity found
            }

            //validate
            var exist = await unitOfWork.WorkflowParameterRepository.GetQuery()
                .AnyAsync(m => m.WorkflowConfigurationId == entity.WorkflowConfigurationId
                               && m.Name == request.Name
                               && m.Id != request.Id);
            if (exist)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow Parameter already exists.");
            }

            entity.Name = request.Name;
            entity.Description = request.Description;
            entity.CustomImplementation = request.CustomImplementation;
            entity.WorkflowConfigurationId = request.WorkflowConfigurationId;

            unitOfWork.WorkflowParameterRepository.Update(entity);
            await unitOfWork.SaveChangesAsync();

            var result = await unitOfWork.WorkflowParameterRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(m => new WorkflowParameterViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    CustomImplementation = m.CustomImplementation,
                    WorkflowConfigurationId = m.WorkflowConfigurationId
                })
                .FirstOrDefaultAsync();

            return result;
        }

    }
}
