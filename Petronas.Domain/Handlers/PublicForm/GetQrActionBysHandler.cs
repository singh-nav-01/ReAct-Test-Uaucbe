using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetQrActionBysHandler : BaseHandler, ICommandHandler<GetQrActionBysCommand, List<KeyValueViewModel>>
    {
        public GetQrActionBysHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<List<KeyValueViewModel>> ExecuteAsync(GetQrActionBysCommand request)
        {
            var users = from qr in unitOfWork.QrCodeRepository.GetQuery().Where(x => x.OpuId == request.OpuId)
                        join user in unitOfWork.UserRepository.GetQuery()
                           on qr.InsertedById equals user.Id
                        select new KeyValueViewModel
                        {
                            Id = user.Id.ToString(),
                            Name = user.DisplayName,
                            EmailUser = user.Email
                        };
            var result = users.OrderBy(x => x.Name).Distinct().ToList();         
            return result;
        }
    }
}
