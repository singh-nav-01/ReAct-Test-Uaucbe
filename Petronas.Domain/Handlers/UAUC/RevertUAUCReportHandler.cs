using Autofac;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class RevertUaucReportHandler : BaseHandler, ICommandHandler<UAUCReportRevertCommand, bool>
    {
        private readonly IComponentContext _componentContext;
        private readonly IApplicationSignInManager _signInManager;
        public RevertUaucReportHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }
        public bool Execute(UAUCReportRevertCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(UAUCReportRevertCommand request)
        {
            var entity = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.RecordId);
            entity.SubmittedDate = null;
            entity.EndorsedDate = null;

            //core
            entity.UpdatedById = _signInManager.CurrentUserId;

            unitOfWork.UAUCReportRepository.Update(entity);

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            await wfBase.Execute(new WorkflowExecutionParam
            {
                RecordId = entity.Id,
                CommandId = request.CommandId,
                UpdatingData = entity,
                UserRemark = request.Remark,
                Title = entity.Observation,
                ReferenceNo = entity.ReportNo,
                OnPostCommandExecution = (recordId, command, state) =>
                {
                    entity.Status = state.DisplayName;
                    return "";
                }
            });

            await unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
