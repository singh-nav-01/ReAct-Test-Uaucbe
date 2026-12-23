using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.MDEmailSending;
using Petronas.Domain.ViewModel.MasterData;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDEmailSending
{
    public class GetMDEmailSendingByEnterpriseIdHandler : BaseHandler, ICommandHandler<GetMDEmailSendingByEnterpriseIdCommand, MDEmailSendingViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GetMDEmailSendingByEnterpriseIdHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<MDEmailSendingViewModel> ExecuteAsync(GetMDEmailSendingByEnterpriseIdCommand request)
        {
            var enterpriseId = request.MDEnterpriseId.HasValue ? request.MDEnterpriseId : _signInManager
                .ListSelectedOpuIds.FirstOrDefault();

            var emailSendingTime = await unitOfWork.MdEmailSettingRepository.GetQuery(true)
                .Where(x => x.MDEnterpriseId == enterpriseId).FirstOrDefaultAsync();

            var emailSending = new MDEmailSendingViewModel();

            if (emailSendingTime == null)
            {
                emailSending.SendingTime = ConfigurationManager.AppSettings[Constant.MDEmailSetting.Hour];
                emailSending.HourPeriods = ConfigurationManager.AppSettings[Constant.MDEmailSetting.HourPeriod];
            }
            else
            {
                emailSending.Id = emailSendingTime.Id;
                emailSending.SendingTime = emailSendingTime.SendingTime;
                emailSending.HourPeriods = emailSendingTime.HourPeriods;
                emailSending.MDEnterpriseId = emailSendingTime.MDEnterpriseId;
            }

            return emailSending;
        }
    }
}
