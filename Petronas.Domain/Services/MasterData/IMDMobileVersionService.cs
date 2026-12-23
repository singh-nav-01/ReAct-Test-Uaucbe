using Petronas.Domain.Commands.MasterData.MDMobileVersion;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IMDMobileVersionService
    {
        #region Methods

        Task<MDMobileVersionViewModel> GetAsync(GetMobileVersionCommand request);

        Task<bool> UpdateAsync(UpdateMobileVersionCommand request);

        #endregion
    }
}