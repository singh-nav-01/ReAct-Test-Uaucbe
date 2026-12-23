using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class CheckDuplicateQrCodeLocationHandler : BaseHandler, ICommandHandler<CheckDuplicateQrCodeLocationCommand, bool>
    {
        public CheckDuplicateQrCodeLocationHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(CheckDuplicateQrCodeLocationCommand request)
        {
            var isExists = unitOfWork.QrCodeRepository.GetQuery().Any(x => x.Id != request.Id && x.OpuId == request.OpuId && x.LocationId == request.LocationId);
            return isExists;
        }
    }
}
                            ;