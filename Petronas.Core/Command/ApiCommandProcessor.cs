using Autofac;
using Petronas.Core.Exception;
using System.Threading.Tasks;

namespace Petronas.Core.Command
{
    public class ApiCommandProcessor : ICommandProcessor
    {
        private readonly IComponentContext componentContext;

        public ApiCommandProcessor(IComponentContext context)
        {
            componentContext = context;
        }

        public Task ProcessAsync<TCommand>(TCommand command)
        {
            var commandHandler = this.componentContext.ResolveOptional<ICommandHandler<TCommand>>();
            if (commandHandler == null)
            {
                throw new CommandHandlerNotFoundException(typeof(TCommand));
            }

            return commandHandler.ExecuteAsync(command);
        }

        public Task<TResult> ProcessAsync<TCommand, TResult>(TCommand command)
        {
            var commandHandler = this.componentContext.ResolveOptional<ICommandHandler<TCommand, TResult>>();
            if (commandHandler == null)
            {
                throw new CommandHandlerNotFoundException(typeof(TCommand));
            }
            return commandHandler.ExecuteAsync(command);
        }
    }
}