using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Model;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class DeleteAllByIdHandler<T> : BaseHandler, ICommandHandler<DeleteAllByIdCommand<T>, int> where T : EntityBase
    {
        public DeleteAllByIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public Task<int> ExecuteAsync(DeleteAllByIdCommand<T> request)
        {
            var guids = request.Id;

            var repository = unitOfWork.Repository<T>();

            repository.Delete(d => guids.Contains(d.Id));

            return unitOfWork.SaveChangesAsync();
        }
    }
}
