using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Services.InsightDashboard;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.InsightDashboard
{
    public class ZetoViolationsService : BaseService, IZetoViolationsService
    {
        public ZetoViolationsService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<List<ZetoTabViewModel>> GetTabAsync(GetZetoTabCommand command)
        {
            return commandProcessor.ProcessAsync<GetZetoTabCommand, List<ZetoTabViewModel>>(command);
        }

        public Task<PaginatedResult<ZetoItemViewModel>> SearchAsync(SearchZetoCommand command)
        {
            return commandProcessor.ProcessAsync<SearchZetoCommand, PaginatedResult<ZetoItemViewModel>>(command);
        }

        public Task<List<ZetoTabByCategoryViewModel>> GetTabByCategoryAsync(GetZetoTabByCategoryCommand command)
        {
            return commandProcessor.ProcessAsync<GetZetoTabByCategoryCommand, List<ZetoTabByCategoryViewModel>>(command);
        }

        public Task<List<ZetoCategoryTablesViewModel>> GetCategoryTablesAsync(GetZetoCategoryTablesCommand command)
        {
            return commandProcessor.ProcessAsync<GetZetoCategoryTablesCommand, List<ZetoCategoryTablesViewModel>>(command);
        }

        public Task<ZetoLineChartViewModel> GetLineChartAsync(GetZetoLineChartCommand command)
        {
            return commandProcessor.ProcessAsync<GetZetoLineChartCommand, ZetoLineChartViewModel>(command);
        }

        public Task<ZetoPotentialIncidentViewModel> GetPotentialIncidentAsync(GetZetoPotentialIncidentCommand command)
        {
            return commandProcessor.ProcessAsync<GetZetoPotentialIncidentCommand, ZetoPotentialIncidentViewModel>(command);
        }

        public Task<ExportExcelZetoViewModel> ExportExcelAsync(ExportExcelZetoCommand command)
        {
            return commandProcessor.ProcessAsync<ExportExcelZetoCommand, ExportExcelZetoViewModel>(command);
        }

        public Task<ExportExcelZetoMultipleTabViewModel> ExportExcelMultipleTabAsync(ExportExcelZetoMultipleTabCommand command)
        {
            return commandProcessor.ProcessAsync<ExportExcelZetoMultipleTabCommand, ExportExcelZetoMultipleTabViewModel>(command);
        }
    }
}
