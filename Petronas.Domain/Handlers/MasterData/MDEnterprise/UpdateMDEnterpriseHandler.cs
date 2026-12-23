using Hangfire;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDEnterprise;
using Petronas.Domain.Helpers;
using Petronas.Domain.Jobs;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDEnterprise
{
    public class UpdateMDEnterpriseHandler : BaseHandler, ICommandHandler<UpdateMDEnterpriseCommand, bool>
    {
        private readonly IBackgroundJobClient _backgroundJobClient;

        public UpdateMDEnterpriseHandler(IPetronasUnitOfWork unitOfWork, IBackgroundJobClient backgroundJobClient) : base(unitOfWork)
        {
            _backgroundJobClient = backgroundJobClient;
        }

        public async Task<bool> ExecuteAsync(UpdateMDEnterpriseCommand request)
        {
            // validate
            var entity = await unitOfWork.MDEnterpriseRepository.GetQuery(true).FirstOrDefaultAsync(x => x.Id == request.Id);
            if (entity == null)
                throw new ArgumentException(Constant.ErrorFromServer + "The enterprise does not exist.");

            if (request.EnterpriseParentId == Guid.Empty)
                request.EnterpriseParentId = null;

            entity.Name = request.Name;
            entity.Description = request.Description;
            entity.AcronymName = request.AcronymName;
            entity.ColorCode = request.ColorCode;
            entity.IsActive = request.IsActive;
            entity.IsTenantCare = request.IsTenantCare;

            //unitOfWork.MDEnterpriseRepository.Update(entity);
            var result = await unitOfWork.SaveChangesAsync() > 0;
            if (result)
            {
                HierarchyHelper.ClearOrganizationTree();
                _backgroundJobClient.Enqueue((IResetOrganizationTreeJob job) => job.ResetOrgTree());
            }

            return result;
        }
    }
}
