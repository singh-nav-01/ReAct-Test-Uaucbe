using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class DeleteNotificationHandler : BaseHandler, ICommandHandler<DeleteNotificationCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        public DeleteNotificationHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }
        public bool Execute(DeleteNotificationCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(DeleteNotificationCommand request)
        {
            var workFlowHistorys = unitOfWork.WorkflowHistoryRepository
                .GetQuery()
                .Where(x => request.WorkFlowHistoryIds.Contains(x.Id)).ToList();

            for (int i = 0; i < workFlowHistorys.Count; i++)
            {
                if (workFlowHistorys[i].IsMarkedAsDelete != request.IsDeleteNotifications[i]
                     && request.IsDeleteNotifications[i].HasValue)
                {
                    workFlowHistorys[i].IsMarkedAsDelete = request.IsDeleteNotifications[i].Value;
                    unitOfWork.WorkflowHistoryRepository.Update(workFlowHistorys[i]);
                }
            }

            await unitOfWork.SaveChangesAsync();
            return true;

        }
    }
}
