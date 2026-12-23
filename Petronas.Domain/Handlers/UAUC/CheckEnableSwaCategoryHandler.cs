using Petronas.Core.Command;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class CheckEnableSwaCategoryHandler : BaseHandler, ICommandHandler<CheckEnableSwaCategoryCommand, bool>
    {
        public CheckEnableSwaCategoryHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(CheckEnableSwaCategoryCommand request)
        {
            return CommonHelper.GetAppSettingBooleanValue("EnableSwaCategory");
        }
    }
}
