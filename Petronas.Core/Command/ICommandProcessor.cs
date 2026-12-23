using System.Threading.Tasks;

namespace Petronas.Core.Command
{
    public interface ICommandProcessor
    {
        Task ProcessAsync<TCommand>(TCommand command);
        Task<TResult> ProcessAsync<TCommand, TResult>(TCommand command);
    }
}