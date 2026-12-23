using Autofac;
using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUCIntegration;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUCIntegration
{
    public class EnterpriseGetUhseTenantListHandler : BaseHandler,
        ICommandHandler<EnterpriseGetUhseTenantListCommand, List<Guid>>
    {
        public EnterpriseGetUhseTenantListHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext) :
            base(unitOfWork)
        {

        }
        public async Task<List<Guid>> ExecuteAsync(EnterpriseGetUhseTenantListCommand request)
        {

            var lstUhseTenantIds = await
                unitOfWork.MDEnterpriseRepository.GetQuery().Where(t => t.UhseTenantId != Guid.Empty)
                    .Select(t => t.UhseTenantId).Distinct().ToListAsync();

            return lstUhseTenantIds;
        }
    }
}
