using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDFiveStarTenant
{
    public class CreateMDFiveStarTenantHandler : BaseHandler, ICommandHandler<CreateMDFiveStarTenantCommand, bool>
    {
        public CreateMDFiveStarTenantHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }
        public async Task<bool> ExecuteAsync(CreateMDFiveStarTenantCommand request)
        {
            var mdFiveStarTenant = unitOfWork.MDFiveStarTenantRepository.GetQuery(true);

            var duplicateName = await mdFiveStarTenant.Where(x => x.TenantName.ToLower() == request.TenantName.ToLower()).AnyAsync();

            if (duplicateName)
                throw new ArgumentException(Constant.ErrorFromServer + $"This product name {request.TenantName} is already exists.");

            var entity = new Petronas.Model.Entities.MasterData.MDFiveStarTenant()
            {
                TenantName = request.TenantName,
                IsActive = request.IsActive,
            };

            unitOfWork.MDFiveStarTenantRepository.Add(entity);

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
