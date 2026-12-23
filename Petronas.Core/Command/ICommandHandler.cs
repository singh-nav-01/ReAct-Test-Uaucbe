using System.Threading.Tasks;

namespace Petronas.Core.Command
{
    public partial interface ICommandHandler<in TCommand, TResult>
    {
        Task<TResult> ExecuteAsync(TCommand request);
    }

    public interface ICommandHandler<in TCommand>
    {
        Task ExecuteAsync(TCommand request);
    }
}