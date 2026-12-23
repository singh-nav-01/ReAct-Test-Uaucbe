using Petronas.Core.Command;
using Petronas.Core.Helpers;
using Petronas.Core.Model;
using Petronas.Domain.Commands.User;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class AccountService : BaseService, IAccountService
    {
        public AccountService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public async Task<List<DomainModel>> GetDomainsAsync()
        {
            var ssoHelper = new SsoHelper();
            return await ssoHelper.GetListDomain();
        }

        public void LogOut()
        {
            throw new NotImplementedException();
        }

        public Task<UserBasicInfoModel> ValidateUserAsync(ValidateUserCommand cmd)
        {
            return commandProcessor.ProcessAsync<ValidateUserCommand, UserBasicInfoModel>(cmd);
        }
    }
}
