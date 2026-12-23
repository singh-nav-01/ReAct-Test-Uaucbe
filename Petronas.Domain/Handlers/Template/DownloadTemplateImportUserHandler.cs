using System;
using System.Configuration;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Template;
using RestSharp.Extensions;

namespace Petronas.Domain.Handlers.Template
{
    internal class DownloadTemplateImportUserHandler : BaseHandler,
        ICommandHandler<DownloadTemplateImportUserCommand, byte[]>
    {
        #region Constructor

        public DownloadTemplateImportUserHandler(IComponentContext container, IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        #endregion

        #region Methods
        
        public async Task<byte[]> ExecuteAsync(DownloadTemplateImportUserCommand request)
        {
            // Get template file location.
            var importUserTemplateRelativeUrl =
                ConfigurationManager.AppSettings.Get(Constant.Configuration.ImportUserTemplateFile);
            if (string.IsNullOrEmpty(importUserTemplateRelativeUrl))
                throw new Exception("No import user template file is found");

            var importUserTemplateAbsoluteUrl = HttpContext.Current.Server.MapPath(importUserTemplateRelativeUrl);
            if (!File.Exists(importUserTemplateAbsoluteUrl))
                throw new Exception("No import user template file is found");

            using (var fileStream = File.OpenRead(importUserTemplateAbsoluteUrl))
            {
                return fileStream.ReadAsBytes();
            }
        }

        #endregion
    }
}