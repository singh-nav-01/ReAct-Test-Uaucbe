using Petronas.Core.Command;

namespace Petronas.Data.Infrastructure
{
    public abstract class BaseService
    {
        protected readonly ICommandProcessor commandProcessor;

        protected BaseService(ICommandProcessor commandProcessor)
        {
            this.commandProcessor = commandProcessor;
        }
    }
}
