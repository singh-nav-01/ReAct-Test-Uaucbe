using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetAllZetoViolationHandler : BaseHandler, ICommandHandler<GetAllZetoViolationCommand, List<UaucAnalyticZetoItemViewModel>>
    {
        #region Constructor

        public GetAllZetoViolationHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        #endregion

        public async Task<List<UaucAnalyticZetoItemViewModel>> ExecuteAsync(GetAllZetoViolationCommand request)
        {
            var result = unitOfWork.UAUCAnalyticZetoRepository.GetQuery()
                                                            .OrderBy(x => x.ZetoDescription)
                                                            .Select(x => new UaucAnalyticZetoItemViewModel
                                                            {
                                                                Id = x.Id,
                                                                Description = x.ZetoDescription,
                                                                ImgUrl = x.Image,
                                                                IsActiveMisc = x.IsActiveMisc,
                                                                MiscImgUrl = x.MiscImage,
                                                                IsActive = true,
                                                                UpdatedAt = x.UpdatedAt,
                                                            })
                                                            .ToList();

            return result;
        }
    }
}
