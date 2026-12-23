using ClosedXML.Excel;
using OfficeOpenXml;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.BatchUpload;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.BatchUpload;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Petronas.Domain.Handlers.BatchUpload
{
    public class GenerateVelestoTemplateHandler : BaseHandler, ICommandHandler<GenerateVelestoTemplateCommand, UAUCReportWithChecklistViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IMDLocationService _mdLocationService;
        public GenerateVelestoTemplateHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager, IMDLocationService locationService) : base(unitOfWork)
        {
            _signInManager = signInManager;
            _mdLocationService = locationService;
        }

        public async Task<UAUCReportWithChecklistViewModel> ExecuteAsync(GenerateVelestoTemplateCommand request)
        {
            var velestoUAUCReportImportPath = ConfigurationManager.AppSettings.Get(Constant.Configuration.VelestoImportPath);

            if (string.IsNullOrEmpty(velestoUAUCReportImportPath))
                throw new Exception("No Velesto Report file is found");

            var usersExportAbsoluteUrl = HttpContext.Current.Server.MapPath(velestoUAUCReportImportPath);
            if (!File.Exists(usersExportAbsoluteUrl))
                throw new Exception("No Velesto Report file is found");

            using (var fileStream = File.OpenRead(usersExportAbsoluteUrl))
            using (var memoryStream = new MemoryStream())
            {
                fileStream.CopyTo(memoryStream);
                memoryStream.Seek(0, SeekOrigin.Begin);
                var bytes = memoryStream.ToArray();

                // bytes = await PrepareUsersExport(memoryStream, request.EnterpriseId);

                var exportUsersTemplateResult = new UAUCReportWithChecklistViewModel();
                exportUsersTemplateResult.Content = bytes;
                exportUsersTemplateResult.FileName = Path.GetFileName(usersExportAbsoluteUrl);

                return exportUsersTemplateResult;
            }
        }
    }
}
