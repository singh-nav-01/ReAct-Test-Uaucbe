using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Helpers;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class ApproveRevisedDueDateHandler : BaseHandler, ICommandHandler<ApproveRevisedDueDateCommand, bool>
    {
        private readonly IComponentContext _componentContext;
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;
        private readonly IApplicationSignInManager _signInManager;
        public ApproveRevisedDueDateHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext, PetronasUserManager userManager,
            PetronasRoleManager roleManager, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
        }
        public bool Execute(ApproveRevisedDueDateCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(ApproveRevisedDueDateCommand request)
        {

            var entity = await unitOfWork.ActionItemRepository.GetByIdAsync(request.RecordId);
            if (entity.RevisedDueDate.HasValue)
            {
                entity.DueDate = entity.RevisedDueDate.Value;
                entity.RevisedDueDate = null;
            }

            var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(entity.UAUCReportId);
            var uaucReportNo = uaucReport.ReportNo;

            //core
            entity.UpdatedById = _signInManager.CurrentUserId;

            unitOfWork.ActionItemRepository.Update(entity);

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            await wfBase.Execute(new WorkflowExecutionParam
            {
                RecordId = entity.Id,
                CommandId = request.CommandId,
                UpdatingData = entity,
                Title = entity.ActionDescription,
                Duedate = entity.DueDate,
                ReferenceNo = AutoGenerateHelper.GetTitleByUaucNumber(Constant.UAUC.ReferenceNoFormat.ActionItemNo, uaucReportNo, entity.RunningNumber),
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
