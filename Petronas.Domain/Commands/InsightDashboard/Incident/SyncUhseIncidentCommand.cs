using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;

namespace Petronas.Domain.Commands
{
    public class SyncUhseIncidentCommand : ICommand
    {
        public SyncUhseIncidentCommand()
        {
        }

        private string _integrationRootUrl;
        public string IntegrationRootUrl
        {
            get
            {
                if (string.IsNullOrEmpty(_integrationRootUrl))
                    _integrationRootUrl = CommonHelper.GetAppSetting(Constant.Configuration.HseRootUrl);

                return _integrationRootUrl;
            }
            set
            {
                _integrationRootUrl = value;
            }
        }
    }
}
