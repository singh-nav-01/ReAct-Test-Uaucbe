using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDFiveStarRating
{
    public class DeleteMDFiveStarRatingByIdHandler : BaseHandler, ICommandHandler<DeleteMDFiveStarRatingByIdCommand, bool>
    {
        public DeleteMDFiveStarRatingByIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(DeleteMDFiveStarRatingByIdCommand request)
        {
            var mdFiveStarRating = await unitOfWork.MDFiveStarRatingRepository.GetByIdAsync(request.Id);

            if (mdFiveStarRating == null)
                return false;

            unitOfWork.MDFiveStarRatingRepository.Delete(mdFiveStarRating);

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
