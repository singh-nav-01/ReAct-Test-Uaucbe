using Autofac;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class CheckHasFindingHandler : BaseHandler, ICommandHandler<CheckHasFindingCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        public CheckHasFindingHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }

        public bool Execute(CheckHasFindingCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(CheckHasFindingCommand request)
        {
            var hasfinding = await unitOfWork.FindingRepository
                .GetQuery()
                .AnyAsync(c => c.UAUCReportId == request.UAUCReportId);
            return hasfinding;
        }

    }
}
