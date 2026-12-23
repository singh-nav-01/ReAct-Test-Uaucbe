using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface INearRepeatService
    {
        Task<NearRepeatDonutChartViewModel> GetDonutChartAsync(GetNearRepeatDonutChartCommand command);
        Task<NearRepeatParentCheclistViewModel> GetParentChecklistAsync(GetNearRepeatParentChecklistCommand command);
        Task<List<NearRepeatTabViewModel>> GetTabAsync(GetNearRepeatTabCommand command);
        Task<List<ObservationLocationModel>> GetObservationLocationAsync(GetNearRepeatObservationLocationCommand command);
        Task<PaginatedResult<NearRepeatItemViewModel>> SearchAsync(SearchNearRepeatCommand command);
        Task<NearRepeatLineChartViewModel> GetLineChartAsync(GetNearRepeatLineChartCommand command);
        Task<NearRepeatOpuPotentialInidentViewModel> GetPotentialInidentAsync(GetNearRepeatPotentialInidentCommand command);
        Task<NearRepeatHazardViewModel> GetHazardAsync(GetNearRepeatHazardCommand command);
        Task<List<NearRepeatTabByObservationViewModel>> GetNearRepeatTabForOPUAsync(GetNearRepeatTabByObservationCommand command);
        Task<NearRepeatDuplicateDonutChartViewModel> GetDuplicateDonutChartAsync(GetNearRepeatDuplicateDonutChartCommand command);
        Task<NearRepeatDuplicateParentCheclistViewModel> GetDuplicateParentChecklistAsync(GetNearRepeatDuplicateParentChecklistCommand command);
        Task<List<NearRepeatDuplicateTabViewModel>> GetDuplicateTabAsync(GetNearRepeatDuplicateTabCommand command);
        Task<List<ObservationLocationModel>> GetDuplicateObservationLocationAsync(GetNearRepeatDuplicateObservationLocationCommand command);
        Task<PaginatedResult<NearRepeatDuplicateItemViewModel>> SearchDuplicateAsync(SearchNearRepeatDuplicateCommand command);

        Task<NearRepeatExportExcelViewModel> ExportExcelNearRepeatAsync(NearRepeatExportExcelCommand command);
        Task<NearRepeatDuplicateExportExcelViewModel> ExportExcelDuplicateAsync(NearRepeatDuplicateExportExcelCommand command);
        Task<NearRepeatExportExcelViewModel> ExportExcelNearRepeatMultipleTabAsync(NearRepeatExportMultipleTabExcelCommand command);
        Task<NearRepeatDuplicateExportExcelViewModel> ExportExcelDuplicateMultipleTabAsync(DuplicateExportMultipleTabExcelCommand command);
    }
}
