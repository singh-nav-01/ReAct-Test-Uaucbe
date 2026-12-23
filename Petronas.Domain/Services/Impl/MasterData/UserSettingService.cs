using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MasterData.UserSetting;
using Petronas.Domain.ViewModel.MasterData;
using Petronas.Model.Entities;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public interface IUserSettingService
    {
        Task<List<UserSettingViewModel>> Save(List<UserSettingViewModel> command);
        Task<List<UserSettingViewModel>> GetList(GetUserSettingCommand command);
    }
    public class UserSettingService : BaseService, IUserSettingService
    {
        private readonly IPetronasUnitOfWork _unitOfWork;
        private readonly IApplicationSignInManager _signInManager;
        public UserSettingService(ICommandProcessor commandProcessor, IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(commandProcessor)
        {
            _unitOfWork = unitOfWork;
            _signInManager = signInManager;
        }

        public async Task<List<UserSettingViewModel>> Save(List<UserSettingViewModel> command)
        {
            var paramsData = command.Select(x => new { x.Type, x.NameDashboard }).Distinct().FirstOrDefault();
            if (command != null)
            {
                _unitOfWork.UserSettingRepository.Delete(t => t.Type == paramsData.Type
                                    && t.InsertedById == _signInManager.CurrentUserId
                                    && t.NameDashboard == paramsData.NameDashboard.ToLower());

                foreach (var item in command)
                {
                    _unitOfWork.UserSettingRepository.Add(new UserSetting
                    {
                        Type = item.Type,
                        Name = item.Name,
                        Order = item.Order,
                        IsChecked = item.IsChecked,
                        Code = item.Code,
                        NameDashboard = item.NameDashboard.ToLower(),
                    });
                }

                await _unitOfWork.SaveChangesAsync();
            }

            var request = new GetUserSettingCommand()
            {
                Type = paramsData.Type,
                NameDashboard = paramsData.NameDashboard,
            };

            return await GetList(request);
        }

        public async Task<List<UserSettingViewModel>> GetList(GetUserSettingCommand request)
        {
            var query = _unitOfWork.UserSettingRepository
                .GetQuery(t => t.InsertedById == _signInManager.CurrentUserId);

            if (!string.IsNullOrEmpty(request.Type))
                query = query.Where(x => x.Type == request.Type);

            if (!string.IsNullOrEmpty(request.NameDashboard))
                query = query.Where(x => x.NameDashboard == request.NameDashboard.ToLower());

            var result = await query
                .Select(t => new UserSettingViewModel
                {
                    Name = t.Name,
                    Type = t.Type,
                    Order = t.Order,
                    IsChecked = t.IsChecked,
                    Code = t.Code,
                    NameDashboard = t.NameDashboard,
                })
                .OrderBy(t => t.Order)
                .ThenBy(t => t.Name)
                .ToListAsync();

            return result;
        }
    }
}
