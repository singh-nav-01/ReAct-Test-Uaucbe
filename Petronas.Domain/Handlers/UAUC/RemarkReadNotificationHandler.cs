using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class RemarkReadNotificationHandler : BaseHandler, ICommandHandler<RemarkReadNotificationCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        public RemarkReadNotificationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }
        public bool Execute(RemarkReadNotificationCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(RemarkReadNotificationCommand request)
        {
            var workFlowHistorys = unitOfWork.WorkflowHistoryRepository
                .GetQuery()
                .Where(x => request.WorkFlowHistoryIds.Contains(x.Id)).ToList();

            for (int i = 0; i < workFlowHistorys.Count; i++)
            {
                if (workFlowHistorys[i].IsMarkedAsRead != request.IsRemarkReadNotifications[i]
                     && request.IsRemarkReadNotifications[i].HasValue)
                {
                    workFlowHistorys[i].IsMarkedAsRead = request.IsRemarkReadNotifications[i].Value;
                    unitOfWork.WorkflowHistoryRepository.Update(workFlowHistorys[i]);
                }
            }

            await unitOfWork.SaveChangesAsync();
            return true;

        }
    }
}
