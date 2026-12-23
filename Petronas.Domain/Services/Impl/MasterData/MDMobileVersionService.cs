using Petronas.Core.Command;
using Petronas.Domain.Commands.MasterData.MDMobileVersion;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class MDMobileVersionService : BaseService, IMDMobileVersionService
    {
        #region Methods

        public MDMobileVersionService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<MDMobileVersionViewModel> GetAsync(GetMobileVersionCommand request)
        {
            return commandProcessor.ProcessAsync<GetMobileVersionCommand, MDMobileVersionViewModel>(request);
        }

        public Task<bool> UpdateAsync(UpdateMobileVersionCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateMobileVersionCommand, bool>(request);
        }

        #endregion
    }
}