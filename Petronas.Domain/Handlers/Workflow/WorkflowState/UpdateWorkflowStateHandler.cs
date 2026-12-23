using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowState;
using Petronas.Domain.ViewModel.Workflow.WorkflowState;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;


namespace Petronas.Domain.Handlers.Workflow.WorkflowState
{
    public class UpdateWorkflowStateHandler : BaseHandler, ICommandHandler<UpdateWorkflowStateCommand, WorkflowStateViewModel>
    {
        public UpdateWorkflowStateHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<WorkflowStateViewModel> ExecuteAsync(UpdateWorkflowStateCommand request)
        {
            var entity = await unitOfWork.WorkflowStateRepository.GetQuery().SingleOrDefaultAsync(i => i.Id == request.Id);

            if (entity == null)
            {
                return null;  //no entity found
            }

            //validate
            var exist = await unitOfWork.WorkflowStateRepository.GetQuery()
                .AnyAsync(m => m.WorkflowConfigurationId == entity.WorkflowConfigurationId
                               && m.InternalName == request.InternalName
                               && m.Id != request.Id);
            if (exist)
            {
                throw new ArgumentException(Constant.ErrorFromServer + "This Workflow State already exists.");
            }

            if (request.IsBegin)
            {
                //validate
                var existBeginState = await unitOfWork.WorkflowStateRepository.GetQuery()
                    .AnyAsync(m => m.WorkflowConfigurationId == entity.WorkflowConfigurationId
                                   && m.IsBegin && m.Id != request.Id);
                if (existBeginState)
                {
                    throw new ArgumentException(Constant.ErrorFromServer + "Begin State already exists.");
                }
            }

            entity.InternalName = request.InternalName;
            entity.DisplayName = request.DisplayName;
            entity.Order = request.Order;
            entity.IsBegin = request.IsBegin;
            entity.CustomImplementation = request.CustomImplementation;
            entity.WorkflowConfigurationId = request.WorkflowConfigurationId;
            entity.DefaultMode = request.DefaultMode;

            unitOfWork.WorkflowStateRepository.Update(entity);
            await unitOfWork.SaveChangesAsync();

            var result = await unitOfWork.WorkflowStateRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(m => new WorkflowStateViewModel
                {
                    Id = m.Id,
                    InternalName = m.InternalName,
                    DisplayName = m.DisplayName,
                    Order = m.Order,
                    IsBegin = m.IsBegin,
                    CustomImplementation = m.CustomImplementation,
                    WorkflowConfigurationId = m.WorkflowConfigurationId,
                    DefaultMode = m.DefaultMode
                })
                .FirstOrDefaultAsync();

            return result;
        }

    }
}
