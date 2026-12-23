using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class UpdateColorHandler : BaseHandler, ICommandHandler<UpdateColorCommand, bool>
    {
        public UpdateColorHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(UpdateColorCommand request)
        {
            bool result = false;

            switch (request.TypeName)
            {
                case Constant.EnterpriseType.GroupUnit:
                case Constant.EnterpriseType.SubBusinessUnit:
                    break;
                case Constant.EnterpriseType.BusinessUnit:
                case Constant.EnterpriseType.OPU:
                    var enterpriseItem = await unitOfWork.MDEnterpriseRepository.GetQuery(true)
                        .FirstOrDefaultAsync(x => x.Id == request.Id);
                    if (enterpriseItem == null)
                        throw new ArgumentException(Constant.ErrorFromServer + "The Enterprise does not exist.");

                    enterpriseItem.ColorCode = request.ColorCode;

                    unitOfWork.MDEnterpriseRepository.Update(enterpriseItem);
                    result = await unitOfWork.SaveChangesAsync() > 0;
                    break;
                default:
                    var locationItem = await unitOfWork.MDLocationRepository.GetQuery(true)
                        .FirstOrDefaultAsync(x => x.Id == request.Id);
                    if (locationItem == null)
                        throw new ArgumentException(Constant.ErrorFromServer + "The Location does not exist.");

                    locationItem.ColorCode = request.ColorCode;

                    unitOfWork.MDLocationRepository.Update(locationItem);
                    result = await unitOfWork.SaveChangesAsync() > 0;
                    break;
            }

            return result;
        }
    }
}
