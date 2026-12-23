using Autofac;
using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.ImportTemplates;
using Petronas.Domain.Constants;
using Petronas.Domain.Enums;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.ImportTemplates;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Petronas.Domain.Handlers.ImportTemplates
{
    public class ExportListUserByEnterpriseIdHandler : BaseHandler, ICommandHandler<ExportListUserByEnterpriseCommand, ExportUsersTempalteViewModel>
    {
        #region Constructor
        private readonly IApplicationSignInManager _signInManager;
        public ExportListUserByEnterpriseIdHandler(IComponentContext container, IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        #endregion

        #region Method
        /// <summary>
        /// Execute command asynchoronously
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public async Task<ExportUsersTempalteViewModel> ExecuteAsync(ExportListUserByEnterpriseCommand request)
        {
            // Get template file location
            string usersExprtFilePath = ConfigurationManager.AppSettings.Get(Constant.Configuration.UsersExportFilePath);

            if (string.IsNullOrEmpty(usersExprtFilePath))
                throw new Exception("No users export file is found");

            var usersExportAbsoluteUrl = HttpContext.Current.Server.MapPath(usersExprtFilePath);
            if (!File.Exists(usersExportAbsoluteUrl))
                throw new Exception("No users export file is found");

            using (var fileStream = File.OpenRead(usersExportAbsoluteUrl))
            using (var memoryStream = new MemoryStream())
            {
                fileStream.CopyTo(memoryStream);
                memoryStream.Seek(0, SeekOrigin.Begin);
                var bytes = memoryStream.ToArray();

                bytes = await PrepareUsersExport(memoryStream, request.EnterpriseId);

                var exportUsersTemplateResult = new ExportUsersTempalteViewModel();
                exportUsersTemplateResult.Content = bytes;
                exportUsersTemplateResult.FileName = Path.GetFileName(usersExportAbsoluteUrl);

                return exportUsersTemplateResult;
            }
        }

        protected virtual async Task<byte[]> PrepareUsersExport(MemoryStream memoryStream, Guid enterpriseId)
        {
            using (var xlWorkbook = new XLWorkbook(memoryStream))
            using (var designatedMemoryStream = new MemoryStream())
            {

                if (!xlWorkbook.TryGetWorksheet(UsersExportSheetNameConstant.Department, out var departmentWorksheet))
                {
                    xlWorkbook.AddWorksheet(UsersExportSheetNameConstant.Department);
                }

                departmentWorksheet = xlWorkbook.Worksheet(UsersExportSheetNameConstant.Department);
                var userWorksheet = xlWorkbook.Worksheet(UsersExportSheetNameConstant.User);

                var dbContext = new PetronasDbContext();
                IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, dbContext, null);

                // Get User By Enterprise
                var userQuery = from user in unitOfWork.MDEnterpriseUserMappingRepository.GetQuery(user => string.IsNullOrEmpty(user.User.UserName) == false && user.MDEnterpriseId == enterpriseId)
                            join map in unitOfWork.UserDepartmentMappingRepository.GetQuery().Where(x => x.EnterpriseId == enterpriseId)
                                on user.UserId equals map.UserId into user_map
                            from uMap in user_map.DefaultIfEmpty()
                            join loc in unitOfWork.MDLocationRepository.GetQuery()
                                on uMap.DepartmentId equals loc.Id into locGroup
                            from loc in locGroup.DefaultIfEmpty()
                            select new UsersExportTemplate
                            {
                                Id = user.User.Id,
                                UserName = user.User.UserName,
                                Email = user.User.Email,
                                DepartmentId = uMap.DepartmentId,
                                DepartmentName = loc.Name
                            };
                    //.Select(user => new UsersExportTemplate
                    //{
                    //    Id = user.User.Id,
                    //    Email = user.User.Email,
                    //    UserName = user.User.UserName,
                    //    DepartmentId = user.User.DepartmentId,
                    //}).ToListAsync();
                var users = userQuery.ToList();

                // Get All Deparment By Enterprise
                var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
                var departments = await unitOfWork.MDLocationRepository.GetQuery(false)
                    .Where(c => c.LocationType.Name.Equals(Constant.LocationType.Department)
                    && c.MDEnterpriseId == enterpriseId).OrderBy(c => c.Name).Select(c => c.Name).ToListAsync();

                var rowDepartment = 2;

                // Add Department column to Department sheet
                foreach (var depatment in departments)
                {
                    departmentWorksheet.Cell($"A{rowDepartment}").SetValue(depatment);
                    rowDepartment++;
                }

                // Department worksheet
                var departmentColumnUserValidation = userWorksheet.Column((int)UsersExportTemplateCells.Department).SetDataValidation();
                departmentColumnUserValidation.AllowedValues = XLAllowedValues.List;
                departmentColumnUserValidation.InCellDropdown = true;
                departmentColumnUserValidation.List(departmentWorksheet.Range("A2", $"A{rowDepartment}"));

                // Add data into user work sheet
                AddData(users, enterpriseId, userWorksheet);

                xlWorkbook.SaveAs(designatedMemoryStream);
                return designatedMemoryStream.ToArray();
            }
        }

        private void AddData(List<UsersExportTemplate> users, Guid enterpriseId, IXLWorksheet userWorksheet)
        {
            var currentRow = userWorksheet.FirstRow().RowBelow();

            // Get Opu
            var opuName = unitOfWork.MDEnterpriseRepository.GetQuery(true).Where(e => e.Id == enterpriseId).Select(e => e.Name).FirstOrDefault();

            foreach (var user in users)
            {
                // Get Department
                //if (user.DepartmentId != Guid.Empty)
                //    user.DepartmentName = unitOfWork.MDLocationRepository.GetQuery(false)
                //    .Where(c => c.Id == user.DepartmentId).Select(c => c.Name).FirstOrDefault();

                // Add data
                currentRow.Cell((int)UsersExportTemplateCells.Email).SetValue(user.Email);
                currentRow.Cell((int)UsersExportTemplateCells.UserName).SetValue(user.UserName);
                currentRow.Cell((int)UsersExportTemplateCells.Department).SetValue(user.DepartmentName);
                currentRow.Cell((int)UsersExportTemplateCells.OPU).SetValue(opuName);
                currentRow = currentRow.RowBelow();
            }
        }

        #endregion
    }
}
