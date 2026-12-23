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
    public class CheckHasActionItemHandler : BaseHandler, ICommandHandler<CheckHasActionItemCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        public CheckHasActionItemHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }

        public bool Execute(CheckHasActionItemCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(CheckHasActionItemCommand request)
        {
            var hasactionitem = await unitOfWork.ActionItemRepository
                .GetQuery()
                .AnyAsync(c => c.FindingId == request.FindingId);
            return hasactionitem;
        }

    }
}
