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
    public class UpdateMDFiveStarTenantHandler : BaseHandler, ICommandHandler<UpdateMDFiveStarTenantCommand, bool>
    {
        public UpdateMDFiveStarTenantHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }
        public async Task<bool> ExecuteAsync(UpdateMDFiveStarTenantCommand request)
        {
            var query = unitOfWork.MDFiveStarTenantRepository
                                    .GetQuery(true);

            var mdFiveTenantQuery = query.Where(x => x.Id != request.Id);

            var duplicateName = await mdFiveTenantQuery.Where(x => x.TenantName.ToLower() == request.TenantName.ToLower()).AnyAsync();

            if (duplicateName)
                throw new ArgumentException(Constant.ErrorFromServer + $"This product name {request.TenantName} is already exists.");

            var mdFiveTenantById = await query
                                        .Where(x => x.Id == request.Id)
                                        .FirstOrDefaultAsync();

            mdFiveTenantById.TenantName = request.TenantName;
            mdFiveTenantById.IsActive = request.IsActive;

            unitOfWork.MDFiveStarTenantRepository.Update(mdFiveTenantById);

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
