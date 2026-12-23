using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.InsightDashboard
{
    public class NearRepeatService : BaseService, INearRepeatService
    {
        public NearRepeatService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<NearRepeatDonutChartViewModel> GetDonutChartAsync(GetNearRepeatDonutChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetNearRepeatDonutChartCommand, NearRepeatDonutChartViewModel>(command);
        }

        public Task<NearRepeatParentCheclistViewModel> GetParentChecklistAsync(GetNearRepeatParentChecklistCommand command)
        {
            return commandProcessor.ProcessAsync<GetNearRepeatParentChecklistCommand, NearRepeatParentCheclistViewModel>(command);
        }

        public Task<List<NearRepeatTabViewModel>> GetTabAsync(GetNearRepeatTabCommand command)
        {
            return commandProcessor.ProcessAsync<GetNearRepeatTabCommand, List<NearRepeatTabViewModel>>(command);
        }

        public Task<PaginatedResult<NearRepeatItemViewModel>> SearchAsync(SearchNearRepeatCommand command)
        {
            return commandProcessor.ProcessAsync<SearchNearRepeatCommand, PaginatedResult<NearRepeatItemViewModel>>(command);
        }

        public Task<NearRepeatLineChartViewModel> GetLineChartAsync(GetNearRepeatLineChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetNearRepeatLineChartCommand, NearRepeatLineChartViewModel>(command);
        }

        public Task<NearRepeatOpuPotentialInidentViewModel> GetPotentialInidentAsync(GetNearRepeatPotentialInidentCommand command)
        {
            return commandProcessor.ProcessAsync<GetNearRepeatPotentialInidentCommand, NearRepeatOpuPotentialInidentViewModel>(command);
        }

        public Task<NearRepeatHazardViewModel> GetHazardAsync(GetNearRepeatHazardCommand command)
        {
            return commandProcessor.ProcessAsync<GetNearRepeatHazardCommand, NearRepeatHazardViewModel>(command);
        }

        public Task<List<NearRepeatTabByObservationViewModel>> GetNearRepeatTabForOPUAsync(GetNearRepeatTabByObservationCommand command)
        {
            return commandProcessor.ProcessAsync<GetNearRepeatTabByObservationCommand, List<NearRepeatTabByObservationViewModel>>(command);
        }

        public Task<NearRepeatDuplicateDonutChartViewModel> GetDuplicateDonutChartAsync(GetNearRepeatDuplicateDonutChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetNearRepeatDuplicateDonutChartCommand, NearRepeatDuplicateDonutChartViewModel>(command);
        }

        public Task<NearRepeatDuplicateParentCheclistViewModel> GetDuplicateParentChecklistAsync(GetNearRepeatDuplicateParentChecklistCommand command)
        {
            return commandProcessor.ProcessAsync<GetNearRepeatDuplicateParentChecklistCommand, NearRepeatDuplicateParentCheclistViewModel>(command);
        }

        public Task<List<NearRepeatDuplicateTabViewModel>> GetDuplicateTabAsync(GetNearRepeatDuplicateTabCommand command)
        {
            return commandProcessor.ProcessAsync<GetNearRepeatDuplicateTabCommand, List<NearRepeatDuplicateTabViewModel>>(command);
        }

        public Task<PaginatedResult<NearRepeatDuplicateItemViewModel>> SearchDuplicateAsync(SearchNearRepeatDuplicateCommand command)
        {
            return commandProcessor.ProcessAsync<SearchNearRepeatDuplicateCommand, PaginatedResult<NearRepeatDuplicateItemViewModel>>(command);
        }

        public Task<NearRepeatExportExcelViewModel> ExportExcelNearRepeatAsync(NearRepeatExportExcelCommand command)
        {
            return commandProcessor.ProcessAsync<NearRepeatExportExcelCommand, NearRepeatExportExcelViewModel>(command);
        }

        public Task<NearRepeatDuplicateExportExcelViewModel> ExportExcelDuplicateAsync(NearRepeatDuplicateExportExcelCommand command)
        {
            return commandProcessor.ProcessAsync<NearRepeatDuplicateExportExcelCommand, NearRepeatDuplicateExportExcelViewModel>(command);
        }

        public Task<List<ObservationLocationModel>> GetObservationLocationAsync(GetNearRepeatObservationLocationCommand command)
        {
            return commandProcessor.ProcessAsync<GetNearRepeatObservationLocationCommand, List<ObservationLocationModel>>(command);
        }

        public Task<List<ObservationLocationModel>> GetDuplicateObservationLocationAsync(GetNearRepeatDuplicateObservationLocationCommand command)
        {
            return commandProcessor.ProcessAsync<GetNearRepeatDuplicateObservationLocationCommand, List<ObservationLocationModel>>(command);
        }

        public Task<NearRepeatExportExcelViewModel> ExportExcelNearRepeatMultipleTabAsync(NearRepeatExportMultipleTabExcelCommand command)
        {
            return commandProcessor.ProcessAsync<NearRepeatExportMultipleTabExcelCommand, NearRepeatExportExcelViewModel>(command);
        }

        public Task<NearRepeatDuplicateExportExcelViewModel> ExportExcelDuplicateMultipleTabAsync(DuplicateExportMultipleTabExcelCommand command)
        {
            return commandProcessor.ProcessAsync<DuplicateExportMultipleTabExcelCommand, NearRepeatDuplicateExportExcelViewModel>(command);
        }
    }
}
