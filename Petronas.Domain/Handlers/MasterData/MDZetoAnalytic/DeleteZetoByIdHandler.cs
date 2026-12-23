using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class DeleteZetoByIdHandler : BaseHandler, ICommandHandler<DeleteZetoByIdCommand, bool>
    {
        #region Constructor

        public DeleteZetoByIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        #endregion

        public async Task<bool> ExecuteAsync(DeleteZetoByIdCommand request)
        {
            unitOfWork.UAUCAnalyticZetoRepository.Delete(c => c.Id == request.Id);
            return await unitOfWork.SaveChangesAsync() > 0;
        }
    }
}
