using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetZetoByIdHandler : BaseHandler, ICommandHandler<GetZetoByIdCommand, UaucAnalyticZetoItemViewModel>
    {
        #region Constructor

        public GetZetoByIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        #endregion

        public async Task<UaucAnalyticZetoItemViewModel> ExecuteAsync(GetZetoByIdCommand request)
        {
            var result = unitOfWork.UAUCAnalyticZetoRepository.GetQueryById(request.Id)
                .Select(d => new UaucAnalyticZetoItemViewModel()
                {
                    Id = d.Id,
                    Description = d.ZetoDescription,
                    ImgUrl = d.Image,
                    IsActiveMisc = d.IsActiveMisc,
                    MiscImgUrl = d.MiscImage,
                    IsActive = true,
                })
                .FirstOrDefault();
            if (result == null)
                return new UaucAnalyticZetoItemViewModel();

            return result;
        }
    }
}
