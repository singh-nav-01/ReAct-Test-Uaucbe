using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetQrCodeForPublicFormHandler : BaseHandler, ICommandHandler<GetQrCodeForPublicFormCommand, QrCodeViewModel>
    {
        public GetQrCodeForPublicFormHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<QrCodeViewModel> ExecuteAsync(GetQrCodeForPublicFormCommand request)
        {
            var entity = from qr in unitOfWork.QrCodeRepository.GetQuery().Where(x => x.Id == request.Id)
                          join ent in unitOfWork.MDEnterpriseRepository.GetQuery(true)
                            on qr.OpuId equals ent.Id
                          join loc in unitOfWork.MDLocationRepository.GetQuery(true)
                            on qr.LocationId equals loc.Id
                          select new QrCodeViewModel
                          {
                              OpuId = qr.OpuId,
                              OpuName = ent.Name,
                              IsEnterpriseActive = ent.IsActive,
                              LocationId = qr.LocationId,
                              LocationName = loc.Name,
                              IsLocationActive = loc.IsActive,
                              IsActive = qr.IsActive
                          };
            var result = entity.FirstOrDefault();
            if(result != null && result.IsEnterpriseActive.HasValue && result.IsEnterpriseActive.Value)
            {
                // Check Active Location
                var isActive = EnterpriseLocationHelper.HasRootActiveLocation(unitOfWork, result.LocationId.Value, result.OpuId.Value);
                result.IsEnterpriseActive = isActive;
            }
            return result;
        }
    }
}
