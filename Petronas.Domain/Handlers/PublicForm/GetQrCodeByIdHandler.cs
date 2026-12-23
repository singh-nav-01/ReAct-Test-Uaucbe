using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetQrCodeByIdHandler : BaseHandler, ICommandHandler<GetQrCodeCommand, QrCodeViewModel>
    {
        public GetQrCodeByIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<QrCodeViewModel> ExecuteAsync(GetQrCodeCommand request)
        {
            var entity = unitOfWork.QrCodeRepository.GetQuery().FirstOrDefault(x => x.Id == request.Id);
            var result = new QrCodeViewModel
            {
                Id = request.Id
            };
            if (entity != null)
            {
                result.OpuId = entity.OpuId;
                result.LocationId = entity.LocationId;
                result.LocationName = unitOfWork.MDLocationRepository.GetQuery().Where(x => x.Id == entity.LocationId).Select(x => x.Name).FirstOrDefault();
                result.IsActive = entity.IsActive;
                result.Remarks = entity.Remarks;
                result.ContactPerson1Name = entity.ContactPerson1Name;
                result.ContactPerson1Number = entity.ContactPerson1Number;
                result.ContactPerson2Name = entity.ContactPerson2Name;
                result.ContactPerson2Number = entity.ContactPerson2Number;
                result.SetTemplateIn = entity.SetTemplateIn;
                result.Url = entity.Url;
            }
            string url = entity != null
                            ? entity.Url
                            : string.Format("{0}public-form/qr-code/{1}", ConfigurationManager.AppSettings["ClientURL"], request.Id);
            result.QrImageBase64 = QrHelper.GenerateQrImage(url);
            return result;
        }
    }
}
