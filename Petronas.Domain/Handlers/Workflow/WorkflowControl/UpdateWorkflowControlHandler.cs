using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowControl;
using Petronas.Domain.ViewModel.Workflow.WorkflowControl;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowControl
{
    public class UpdateWorkflowControlHandler : BaseHandler, ICommandHandler<UpdateWorkflowControlCommand, WorkflowControlDetailViewModel>
    {
        private readonly IComponentContext _componentContext;
        public UpdateWorkflowControlHandler(IComponentContext container, IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _componentContext = container;
        }

        public async Task<WorkflowControlDetailViewModel> ExecuteAsync(UpdateWorkflowControlCommand request)
        {
            var entity = await unitOfWork.WorkflowControlRepository.GetQuery().SingleOrDefaultAsync(i => i.Id == request.Id);

            if (entity == null)
            {
                return null;  //no entity found
            }

            //validate
            var exist = await unitOfWork.WorkflowControlRepository.GetQuery()
                .AnyAsync(m => m.WorkflowConfigurationId == entity.WorkflowConfigurationId
                               && m.Name == request.Name
                               && m.Id != request.Id);
            if (exist)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow Control already exists.");
            }

            entity.Name = request.Name;
            entity.Description = request.Description;
            entity.Type = request.Type;

            unitOfWork.WorkflowControlRepository.Update(entity);
            await unitOfWork.SaveChangesAsync();

            var result = await unitOfWork.WorkflowControlRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(wflc => new WorkflowControlDetailViewModel
                {
                    Id = wflc.Id,
                    Name = wflc.Name,
                    Description = wflc.Description,
                    Type = wflc.Type,
                    WorkflowConfigurationId = wflc.WorkflowConfigurationId

                })
                .FirstOrDefaultAsync();

            return result;
        }

    }
}
