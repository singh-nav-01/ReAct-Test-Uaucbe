using Autofac;
using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Enums;
using Petronas.Domain.Models;
using Petronas.Domain.ViewModel.ImportTemplates;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.ImportTemplates
{
    public class BaseImportUsersUpdateDepartmentHandler : BaseHandler, ICommandHandler<ImportUsersUpdateDepartmentCommand, ImportUsersToUpdateDepartmentViewModel>
    {
        private readonly ILifetimeScope _lifetimeScope;
        private readonly IApplicationSignInManager _signInManager;

        public BaseImportUsersUpdateDepartmentHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager, ILifetimeScope lifetimeScope) : base(unitOfWork)
        {
            _signInManager = signInManager;
            _lifetimeScope = lifetimeScope;
        }

        public async Task<ImportUsersToUpdateDepartmentViewModel> ExecuteAsync(ImportUsersUpdateDepartmentCommand request)
        {
            try
            {

                // Get Attachment
                var attachment = request.Attachment;

                var opuIds = _signInManager.ListSelectedOpuIds;
                if (opuIds.Count != 1)
                {
                    throw new Exception("Cannot update to node the isn't an OPU");
                }

                // Get current select opu
                var opuId = opuIds.FirstOrDefault();

                int userCount = 0;

                using (var uploadExcelStream = new MemoryStream(request.Attachment.Buffer))
                using (var workbook = new XLWorkbook(uploadExcelStream))
                {
                    // get all row in the user sheet
                    var rows = workbook.Worksheet(Constants.UsersExportSheetNameConstant.User).Rows();

                    // Whether current row is the first row or not.
                    // First row contains fields header, therefore, it should be ignored.
                    var bIsFirstRow = true;

                    // list of user row
                    var userRows = new List<UserRowModel>();

                    var userFromFile = new List<UsersExportTemplate>();

                    var listTotalUser = new List<List<UsersExportTemplate>>();

                    var userUpdateCount = 0;


                    // list opu row
                    var enterprises = rows.Select(row => row.Cell((int)UsersExportTemplateCells.OPU).Value.ToString().Trim()).ToList();

                    var enterpriseName = enterprises[1];

                    var enterprise = unitOfWork.MDEnterpriseRepository.GetQuery(true).Where(e => e.Name == enterpriseName).FirstOrDefault();

                    var departments = unitOfWork.MDLocationRepository.GetQuery(false)
                    .Where(c => c.LocationType.Name.Equals(Constant.LocationType.Department)
                    && c.MDEnterpriseId == enterprise.Id).OrderBy(c => c.Name).ToList();

                    userFromFile = ReadDataFromExcelFile(unitOfWork, rows, departments);

                    userFromFile.RemoveAll(u => u.UserName == null && u.Email == null);

                    // calculate batch size
                    var batchSize = userFromFile.Count / 15;

                    if (batchSize == 0)
                        batchSize += 1;

                    listTotalUser = SplitAndReturn(userFromFile, batchSize);

                    var tasks = new List<Task>();

                    for (var i = 0; i < listTotalUser.Count(); i++)
                    {
                        var list = listTotalUser[i];
                        var t = Task.Run(async () =>
                        {
                            using (var scope = _lifetimeScope.BeginLifetimeScope())
                            {
                                var worker = scope.Resolve<ImportUsersToUpdateDepartmentHandler>();
                                var response = await worker.ExecuteAsync(list, /*users*/ enterprise.Id);
                            }

                            userUpdateCount = userUpdateCount + list.Count;
                        });

                        tasks.Add(t);
                    }

                    //Convert list record error to byte array
                    await Task.WhenAll(tasks).ContinueWith((t) =>
                    {

                    });

                    await unitOfWork.SaveChangesAsync();

                    return new ImportUsersToUpdateDepartmentViewModel
                    {
                        Message = String.Format("{0} users are updated Department", userUpdateCount)
                    };
                }

            }
            catch (Exception e)
            {
                throw new ArgumentException();
            }
        }

        private List<UsersExportTemplate> ReadDataFromExcelFile(IPetronasUnitOfWork unitOfWork, IXLRows rows, List<MDLocation> departments)
        {
            // First row contains fields header, therefore, it should be ignored.
            var bIsFirstRow = true;

            var userReads = new List<UsersExportTemplate>();

            foreach (var row in rows)
            {
                if (bIsFirstRow)
                {
                    bIsFirstRow = false;
                    continue;
                }

                var userRow = new UsersExportTemplate();

                var emailCell = row.Cell((int)UsersExportTemplateCells.Email).Value.ToString();
                var userNameCell = row.Cell((int)UsersExportTemplateCells.UserName).Value.ToString();
                var departmentCell = row.Cell((int)UsersExportTemplateCells.Department).Value.ToString();


                var department = departments.Where(d => d.Name == departmentCell).FirstOrDefault();

                if (department != null)
                {
                    userRow.Email = emailCell;
                    userRow.UserName = userNameCell;
                    userRow.DepartmentId = department.Id;
                }
                userReads.Add(userRow);
            }
            return userReads;
        }

        public List<List<UsersExportTemplate>> SplitAndReturn(List<UsersExportTemplate> users, int size)
        {
            List<List<UsersExportTemplate>> smallList = new List<List<UsersExportTemplate>>();
            for (int i = 0; i < users.Count; i++)
            {
                if (i + size > users.Count)
                {
                    List<UsersExportTemplate> small = users.GetRange(i, users.Count - i);
                    smallList.Add(small);
                    i = i + size;
                }
                else
                {
                    List<UsersExportTemplate> small = users.GetRange(i, size);
                    smallList.Add(small);
                    i = i + size - 1;
                }
            }
            return smallList;

        }
    }
}
