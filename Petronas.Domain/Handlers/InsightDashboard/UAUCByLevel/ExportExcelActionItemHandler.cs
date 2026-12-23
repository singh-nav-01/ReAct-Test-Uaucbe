using Petronas.Core.Command;
using Petronas.Core.Helpers;
using Petronas.Core.Helpers.CustomAttributes;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class ExportExcelActionItemHandler : BaseExportExcelHandler, ICommandHandler<ExportExcelActionItemCommand, UAUCByLevelExportExcelActionItemViewModel>
    {
        public ExportExcelActionItemHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork, signInManager)
        {
        }

        public async Task<UAUCByLevelExportExcelActionItemViewModel> ExecuteAsync(ExportExcelActionItemCommand request)
        {
            var query = unitOfWork.ActionItemRepository.GetQuery()
                .Select(d => new
                {
                    Id = d.Id,
                    ReportId = d.UAUCReportId,
                    ReportRefNo = d.UAUCReport.ReportNo,
                    RunningNumber = d.RunningNumber,

                    Description = d.ActionDescription,
                    Status = d.Status,
                    DueDate = d.DueDate,
                    ActionParty = d.ActionPartyUser.Email,
                    ActionVerifier = d.ActionVerifierUser.Email,
                });

            query = query.Where(d => d.ReportId == request.ReportId);

            // Select
            var searchResult = query.Select(d => new ExportExcelActionItemModel()
            {
                Id = d.Id,
                ReportRefNo = d.ReportRefNo,
                RunningNumber = d.RunningNumber,
                Description = d.Description,
                Status = d.Status,
                DueDate = d.DueDate,
                ActionPartyEmail = d.ActionParty,
                ActionVerifierEmail = d.ActionVerifier,
            })
                .ToList();

            var filterTableResult = CommonHelper.ConvertListToDataTableWithPosition(searchResult, typeof(ExcelHeaderAttribute));
            string levelName = GetLevelName(request);
            var excel = CreateExcelFile(levelName, "UAUCByLevel_ActionItem", filterTableResult);
            var result = new UAUCByLevelExportExcelActionItemViewModel
            {
                FileName = excel.FileName,
                FileStream = excel.FileStream
            };

            return result;
        }
    }
}
