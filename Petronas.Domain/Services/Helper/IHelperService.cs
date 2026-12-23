using System.Threading.Tasks;
using Petronas.Domain.Commands.Helper;
using Petronas.Domain.ViewModel.Breadcrumb;

namespace Petronas.Domain.Services.Helper
{
    public interface IHelperService
    {
        Task<BreadscrumbResultViewModel> GenerateBreadscrumb(GenerateBreadscrumbCommand request);

    }
}
