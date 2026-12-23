using Petronas.Core.Command;

namespace Petronas.Domain.Services.Impl
{
    //Move Base Service to Infr
    public abstract class BaseService
    {
        protected readonly ICommandProcessor commandProcessor;

        protected BaseService(ICommandProcessor commandProcessor)
        {
            this.commandProcessor = commandProcessor;
        }
    }
}
