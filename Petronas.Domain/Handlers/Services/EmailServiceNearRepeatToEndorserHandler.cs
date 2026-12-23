using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.Services;
using Petronas.Domain.Constants;
using Petronas.Domain.Enums;
using Petronas.Domain.ViewModel;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Petronas.Domain.Handlers.Services
{
    public class EmailServiceNearRepeatToEndorserHandler : BaseHandler, ICommandHandler<EmailServiceNearRepeatToEndorserCommand, bool>
    {
        #region
        private readonly IStorageUnitOfWork _storageUnitOfWork;
        private readonly IApplicationSignInManager _signInManager;
        #endregion

        #region Constructors

        public EmailServiceNearRepeatToEndorserHandler(IPetronasUnitOfWork unitOfWork, IStorageUnitOfWork storageUnitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
            _storageUnitOfWork = storageUnitOfWork;
        }

        #endregion

        #region Method

        public async Task<bool> ExecuteAsync(EmailServiceNearRepeatToEndorserCommand request)
        {
            var emailTemplate = unitOfWork.EmailTemplateRepository.GetQuery().Where(e => e.Name == "Near Repeats and Duplicate").FirstOrDefault();
            string emailSubject = emailTemplate.EmailSubject;
            string emailBodyTemplate = emailTemplate.EmailBody;

            try
            {
                var endorserRoleId = unitOfWork.RoleRepository.GetQuery().Where(r => r.Name == Constant.UserRole.UAUCEndorser && r.IsActive).Select(x => x.Id).FirstOrDefault();
                var reporterRoleId = unitOfWork.RoleRepository.GetQuery().Where(r => r.Name == Constant.UserRole.UAUCReporter && r.IsActive).Select(x => x.Id).FirstOrDefault();
                var startDate = DateTime.Today.AddDays(-7);
                var endDate = DateTime.Now;
                var uaucNearRepeatEmails = unitOfWork.UAUCNearRepeatEmailRepository.GetQuery().Where(u => u.Date >= startDate && u.Date <= endDate && u.IsDeleted == false);

                var uaucReportLastWeek = unitOfWork.UAUCReportRepository.GetQuery().Where(u => u.ObservationDateTime >= startDate && u.ObservationDateTime <= endDate && u.HazardClassification != Constant.UAUC.HazardClassification.SafeAct);

                var uaucNearRepeatEmailQuery = (from q in uaucNearRepeatEmails
                                                join u in uaucReportLastWeek on q.Id equals u.Id
                                                select new UAUCNearRepeatEmailViewModel()
                                                {
                                                    ReportNo = u.ReportNo,
                                                    DateTime = q.Date.ToString(),
                                                    LocationId = q.LocationId,
                                                    Category = u.HazardClassification,
                                                    Observation = q.Observation,
                                                    CorrectImmediateAction = q.CorrectionImmediateAction,
                                                    LocationName = u.Location.Name,
                                                    ReporterId = q.Reporter,
                                                    ReporterEmail = q.Email,
                                                    SuperiorEmail = q.SuperiorEmail
                                                }).ToList();

                var locationIds = uaucNearRepeatEmailQuery.Select(u => u.LocationId).Distinct().ToList();

                var locationNames = new List<string>();

                var listUaucNearRepeatEmailViewModel = new List<List<UAUCNearRepeatEmailViewModel>>();

                foreach (var locationId in locationIds)
                {
                    var uaucNearRepeatEmailViewModels = new List<UAUCNearRepeatEmailViewModel>();
                    var endorsereEmails = new List<string>();
                    var reporterEmails = new List<string>();
                    var superiorEmails = new List<string>();

                    var endorserRoleGroupPropertyId = unitOfWork.MDRoleGroupPropertyRepository.GetQuery()
                        .Where(rg => rg.RoleId == endorserRoleId && rg.MDLocationId == locationId && rg.IsActive).Select(x => x.Id).FirstOrDefault();

                    var reporterRoleGroupPropertyId = unitOfWork.MDRoleGroupPropertyRepository.GetQuery()
                        .Where(rg => rg.RoleId == endorserRoleId && rg.MDLocationId == locationId && rg.IsActive).Select(x => x.Id).FirstOrDefault();

                    endorsereEmails = unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery().Where(rgu =>
                            rgu.RoleGroupPropertyId == endorserRoleGroupPropertyId && rgu.IsActive).Select(rgu => rgu.User.Email).ToList();

                    uaucNearRepeatEmailViewModels = uaucNearRepeatEmailQuery.Where(l => l.LocationId == locationId).ToList();

                    reporterEmails = uaucNearRepeatEmailViewModels.Select(u => u.ReporterEmail).Distinct().ToList();

                    superiorEmails = uaucNearRepeatEmailViewModels.Select(u => u.SuperiorEmail).Distinct().ToList();

                    var listCCEmail = reporterEmails.Concat(superiorEmails);
                    var uaucNearRepeatsAndDuplicateTemplate = await GenerateNearRepeatAndDuplicateTemplate(uaucNearRepeatEmailViewModels);

                    var attachmentEntity = new Model.Entities.StorageAttachment
                    {
                        Id = Guid.NewGuid(),
                        FileName = uaucNearRepeatsAndDuplicateTemplate.FileName,
                        DocumentType = "Others",
                        ContentFile = uaucNearRepeatsAndDuplicateTemplate.Content,
                        Mime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        IsDeleTable = true,
                        InsertedById = _signInManager.CurrentUserId,
                        UpdatedById = _signInManager.CurrentUserId,
                        InsertedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now,
                        IsDeleted = false,
                        Extension = ".xlsx"
                    };

                    _storageUnitOfWork.AttachmentRepository.Add(attachmentEntity);

                    unitOfWork.EmailQueueRepository.Add(new EmailQueue
                    {
                        ReceiverEmails = string.Join(";", endorsereEmails),
                        EmailTitle = emailSubject,
                        CCEmails = string.Join(";", listCCEmail),
                        EmailContent = emailBodyTemplate,
                        Attachments = attachmentEntity.Id.ToString(),
                        IsBodyHtml = true,
                        TrialCount = 0,
                        IsDeleted = false,
                    });
                }
                await _storageUnitOfWork.SaveChangesAsync();
                await unitOfWork.SaveChangesAsync();
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }

        #endregion

        #region Methods

        public async Task<NearRepeatAndDuplicateTemplateViewModel> GenerateNearRepeatAndDuplicateTemplate(List<UAUCNearRepeatEmailViewModel> request)
        {
            // Get template file NearRepeatsAndDuplicate
            string nearRepeatsAndDuplicateAppSettingTemplatePath = ConfigurationManager.AppSettings.Get(Constant.Configuration.NearRepeatsAndDuplicateTemplatePath);
            string defaultTemplatePath = "~/Areas/Data/NearRepeatsAndDuplicate_[Location]_[DateExtract].xlsx";
            string nearRepeatsAndDuplicateTemplatePath = !string.IsNullOrEmpty(nearRepeatsAndDuplicateAppSettingTemplatePath) ? nearRepeatsAndDuplicateAppSettingTemplatePath : defaultTemplatePath;

            if (string.IsNullOrEmpty(nearRepeatsAndDuplicateTemplatePath))
                throw new Exception("No near repeats and duplicate file is found");

            var usersExportAbsoluteUrl = HttpContext.Current.Server.MapPath(nearRepeatsAndDuplicateTemplatePath);
            if (!File.Exists(usersExportAbsoluteUrl))
                throw new Exception("No near repeats and duplicate file is found");

            using (var fileStream = File.OpenRead(usersExportAbsoluteUrl))
            using (var memoryStream = new MemoryStream())
            {
                fileStream.CopyTo(memoryStream);
                memoryStream.Seek(0, SeekOrigin.Begin);
                var bytes = memoryStream.ToArray();

                bytes = await PrepareUsersExport(memoryStream, request);

                var exportUsersTemplateResult = new NearRepeatAndDuplicateTemplateViewModel();
                exportUsersTemplateResult.Content = bytes;
                exportUsersTemplateResult.FileName = "NearRepeatsAndDuplicate_" + request[0].LocationName + "_" + DateTime.Now.ToString("yyyy-MM-dd");

                return exportUsersTemplateResult;
            }
        }

        protected virtual async Task<byte[]> PrepareUsersExport(MemoryStream memoryStream, List<UAUCNearRepeatEmailViewModel> request)
        {
            using (var xlWorkbook = new XLWorkbook(memoryStream))
            using (var designatedMemoryStream = new MemoryStream())
            {
                var nearRepeatsAndDuplicateWorksheet = xlWorkbook.Worksheet(NearRepeatsAndDuplicateContants.NearRepeatsAndDuplicate);

                var dbContext = new PetronasDbContext();
                IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, dbContext, null);

                // Add data into user work sheet
                AddData(request, nearRepeatsAndDuplicateWorksheet);

                xlWorkbook.SaveAs(designatedMemoryStream);
                return designatedMemoryStream.ToArray();
            }
        }

        private void AddData(List<UAUCNearRepeatEmailViewModel> uaucNearRepeatEmails, IXLWorksheet userWorksheet)
        {
            var currentRow = userWorksheet.FirstRow().RowBelow();
            foreach (var uaucNearRepeatEmail in uaucNearRepeatEmails)
            {
                var observerId = Guid.Parse(uaucNearRepeatEmail.ReporterId);
                var observer = unitOfWork.UserRepository.GetQuery().Where(u => u.Id == observerId).Select(u => u.DisplayName).FirstOrDefault();
                // Add data
                currentRow.Cell((int)NearRepeatsAndDuplicateCells.ReportNo).SetValue(uaucNearRepeatEmail.ReportNo);
                currentRow.Cell((int)NearRepeatsAndDuplicateCells.DateAndTime).SetValue(uaucNearRepeatEmail.DateTime);
                currentRow.Cell((int)NearRepeatsAndDuplicateCells.Site).SetValue(uaucNearRepeatEmail.LocationName);
                currentRow.Cell((int)NearRepeatsAndDuplicateCells.Category).SetValue(uaucNearRepeatEmail.Category);
                currentRow.Cell((int)NearRepeatsAndDuplicateCells.Observation).SetValue(uaucNearRepeatEmail.Observation);
                currentRow.Cell((int)NearRepeatsAndDuplicateCells.Observer).SetValue(observer);
                currentRow.Cell((int)NearRepeatsAndDuplicateCells.CorrectImmediateAction).SetValue(uaucNearRepeatEmail.CorrectImmediateAction);
                currentRow = currentRow.RowBelow();
            }
        }

        #endregion
    }
}
