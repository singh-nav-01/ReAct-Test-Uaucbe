using Petronas.Core.Model;
using Petronas.Domain.Commands.User;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IAccountService
    {
        void LogOut();
        Task<UserBasicInfoModel> ValidateUserAsync(ValidateUserCommand cmd);
        Task<List<DomainModel>> GetDomainsAsync();
    }
}
