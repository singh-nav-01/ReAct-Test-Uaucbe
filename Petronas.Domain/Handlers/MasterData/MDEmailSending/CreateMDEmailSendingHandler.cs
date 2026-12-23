using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDEmailSending;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDEmailSending
{
    public class CreateMDEmailSendingHandler : BaseHandler, ICommandHandler<CreateMDEmailSendingCommand, bool>
    {
        private readonly IApplicationSignInManager _singInManager;

        public CreateMDEmailSendingHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager singInManager) : base(unitOfWork)
        {
            _singInManager = singInManager;
        }

        public async Task<bool> ExecuteAsync(CreateMDEmailSendingCommand request)
        {
            var selectOpuId = _singInManager.ListSelectedOpuIds.FirstOrDefault();
            var repository = unitOfWork.MdEmailSettingRepository;

            //validate 
            var exist = await repository.GetQuery(true).AnyAsync(x => x.MDEnterpriseId == request.MDEnterpriseId);
            if (exist)
            {
                var mdEmailSending = await unitOfWork.MdEmailSettingRepository.GetQuery(true)
                    .Where(x => x.Id == request.Id && x.MDEnterpriseId == selectOpuId).FirstOrDefaultAsync();

                if (mdEmailSending == null)
                {
                    return false;
                }

                mdEmailSending.SendingTime = request.SendingTime;
                mdEmailSending.HourPeriods = request.HourPeriods;

                repository.Update(mdEmailSending);

                await unitOfWork.SaveChangesAsync();

                return true;
            }

            var entity = new Model.Entities.MDEmailSetting
            {
                Id = request.Id,
                SendingTime = !string.IsNullOrEmpty(request.SendingTime) ? request.SendingTime : ConfigurationManager.AppSettings[Constant.MDEmailSetting.Hour],
                HourPeriods = !string.IsNullOrEmpty(request.HourPeriods) ? request.HourPeriods : ConfigurationManager.AppSettings[Constant.MDEmailSetting.HourPeriod],
                MDEnterpriseId = selectOpuId,
                IsActive = true,
            };

            repository.Add(entity);

            await unitOfWork.SaveChangesAsync();

            return true;
        }

    }
}
