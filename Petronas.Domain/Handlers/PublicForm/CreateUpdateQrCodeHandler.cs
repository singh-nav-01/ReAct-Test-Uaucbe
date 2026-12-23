using System.Configuration;
using System.Linq;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using System.Threading.Tasks;
using Petronas.Domain.Commands;
using Petronas.Model.Entities;

namespace Petronas.Domain.Handlers
{
    public class CreateUpdateQrCodeHandler : BaseHandler, ICommandHandler<CreateUpdateQrCodeCommand, bool>
    {
        public CreateUpdateQrCodeHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(CreateUpdateQrCodeCommand request)
        {
            var entity = unitOfWork.QrCodeRepository.GetQuery().FirstOrDefault(x => x.Id == request.Id);
            var isNew = entity == null;
            if (isNew)
            {
                var clientUrl = ConfigurationManager.AppSettings["ClientURL"];
                entity = new MDQrCode
                {
                    Id = request.Id,
                    OpuId = request.OpuId,
                    Url = string.Format("{0}/public-form/qr-code/{1}", clientUrl.TrimEnd('/'), request.Id),
                };
            }
            entity.LocationId = request.LocationId;
            entity.IsActive = request.IsActive.HasValue ? request.IsActive.Value : entity.IsActive;
            entity.Remarks = request.Remarks;
            entity.ContactPerson1Name = request.ContactPerson1Name;
            entity.ContactPerson1Number = request.ContactPerson1Number;
            entity.ContactPerson2Name= request.ContactPerson2Name;
            entity.ContactPerson2Number = request.ContactPerson2Number;
            entity.SetTemplateIn = request.SetTemplateIn;

            if (isNew)
            {
                unitOfWork.QrCodeRepository.Add(entity);
            }
            else
            {
                unitOfWork.QrCodeRepository.Update(entity);
            }
            
            var result = await unitOfWork.SaveChangesAsync() > 0;
            return result;
        }
    }
}
