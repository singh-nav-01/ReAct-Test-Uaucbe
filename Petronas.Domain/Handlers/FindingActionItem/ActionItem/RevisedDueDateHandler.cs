using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.Helpers;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class RevisedDueDateHandler : BaseHandler, ICommandHandler<RevisedDueDateCommand, bool>
    {
        #region Properties

        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;
        #endregion

        #region Constructor

        public RevisedDueDateHandler(IPetronasHistoryTrackingUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IComponentContext componentContext,
            PetronasRoleManager roleManager,
            IUserIdentity userIdentity,
            IApplicationSignInManager signInManager) : base(unitOfWork, userManager, userIdentity)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        #endregion

        public bool Execute(RevisedDueDateCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(RevisedDueDateCommand request)
        {
            var entity = await unitOfWork.ActionItemRepository.GetByIdAsync(request.RecordId);
            var uaucReportNo = (await unitOfWork.UAUCReportRepository.GetByIdAsync(entity.UAUCReportId)).ReportNo;

            //if currentUser Group Admin or BUAdmin or OPUAdmin
            var currentUser = _signInManager.CurrentUser;
            var isInRoleUAUCAdministrator = await _userManager.IsInRoleAsync(currentUser.Id, Constant.UserRole.UAUCAdministrator);
            var isInRoleBUAdministrator = await _userManager.IsInRoleAsync(currentUser.Id, Constant.UserRole.BUAdministrator);
            var isInRoleOPUAdministrator = await _userManager.IsInRoleAsync(currentUser.Id, Constant.UserRole.OPUAdministrator);
            if (isInRoleUAUCAdministrator || isInRoleBUAdministrator || isInRoleOPUAdministrator)
            {
                entity.DueDate = request.RevisedDueDate;

                //core
                entity.UpdatedById = _signInManager.CurrentUserId;

                unitOfWork.ActionItemRepository.Update(entity);
                await unitOfWork.SaveChangesAsync();
                return true;
            }

            entity.RevisedDueDate = request.RevisedDueDate;
            entity.HasApprovedRevisedDueDate = true;

            //core
            entity.UpdatedById = _signInManager.CurrentUserId;

            unitOfWork.ActionItemRepository.Update(entity);

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            await wfBase.Execute(new WorkflowExecutionParam
            {
                RecordId = entity.Id,
                CommandId = request.CommandId,
                UpdatingData = entity,
                UserRemark = request.Remark,
                Duedate = entity.DueDate,
                Title = entity.ActionDescription,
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
