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
    public class EmailNotificationForPotentialZetoHandler : BaseHandler, ICommandHandler<EmailNotificationForPetentialZetoCommand, bool>
    {
        #region
        private readonly IStorageUnitOfWork _storageUnitOfWork;
        private readonly IApplicationSignInManager _signInManager;
        #endregion

        #region Constructors

        public EmailNotificationForPotentialZetoHandler(IPetronasUnitOfWork unitOfWork, IStorageUnitOfWork storageUnitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
            _storageUnitOfWork = storageUnitOfWork;
        }

        #endregion

        #region Method

        public async Task<bool> ExecuteAsync(EmailNotificationForPetentialZetoCommand request)
        {
            var emailTemplate = unitOfWork.EmailTemplateRepository.GetQuery().Where(e => e.Name == UAUCPotentialZetoContains.TemplateName).FirstOrDefault();
            string emailSubject = emailTemplate.EmailSubject;
            string emailBodyTemplate = emailTemplate.EmailBody;

            try
            {
                var endorserRoleId = unitOfWork.RoleRepository.GetQuery().Where(r => r.Name == Constant.UserRole.UAUCEndorser && r.IsActive).Select(x => x.Id).FirstOrDefault();
                var reporterRoleId = unitOfWork.RoleRepository.GetQuery().Where(r => r.Name == Constant.UserRole.UAUCReporter && r.IsActive).Select(x => x.Id).FirstOrDefault();
                var startDate = DateTime.Today.AddDays(-7);
                var endDate = DateTime.Now;
                var uaucPotentialZetoEmails = unitOfWork.UAUCPotentialZetoEmailRepository.GetQuery().Where(u => u.IsDeleted == false);

                var uaucReportChecklists = unitOfWork.UAUCReportChecklistRepository.GetQuery().Where(c => c.IsDeleted == false);

                var uaucReportActivities = unitOfWork.UAUCReportActivityRepository.GetQuery().Where(a => a.IsDeleted == false);

                var uaucReportLastWeek = unitOfWork.UAUCReportRepository.GetQuery().Where(u => u.ObservationDateTime >= startDate && u.ObservationDateTime <= endDate && u.HazardClassification != Constant.UAUC.HazardClassification.SafeAct);

                var uaucPotentialZetoEmailQuery = (from p in uaucPotentialZetoEmails
                                                   join u in uaucReportLastWeek on p.ReporterId equals u.Id
                                                   join c in uaucReportChecklists on u.Id equals c.UAUCReportId
                                                   select new UAUCPotentialZetoEmailViewModel()
                                                   {
                                                       ReportNo = u.ReportNo,
                                                       Observation = p.Observation,
                                                       ObservationType = u.HazardClassification,
                                                       Classification = c.Checklist.Name,
                                                       Description = u.HazardDescription,
                                                       StopWork = u.StopWork == false ? "No" : "Yes",
                                                       SWALevel = u.Level.Name,
                                                       SWACategory = u.SWACategory.Name,
                                                       SWAPermitNo = "",
                                                       ReporterName = u.Reporter,
                                                       CompanyId = u.CompanyId,
                                                       CompanyName = u.Company,
                                                       Department = u.Department,
                                                       ObservationDate = u.ObservationDateTime,
                                                       ObservationTime = u.ObservationDateTime,
                                                       SubmissionDate = u.SubmittedDate,
                                                       BuId = u.BuId,
                                                       BusinessUnit = u.Bu.Name,
                                                       MdEnterpriseId = u.MDEnterpriseId,
                                                       ParentLocation = u.Location.LocationParent.Name,
                                                       LocationName = u.Location.Name,
                                                       ExactLocation = u.ExactLocation,
                                                       ReportStatus = u.Status,
                                                       EndorserName = u.EndorserUserName,
                                                       Activity = u.ActivityNames,
                                                       RejectedDate = u.RejectedDate,
                                                       ReasonForRejection = u.ReasonForRejection,
                                                       IsNearRepeats = "",
                                                       IsDuplicate = "",
                                                       TrendingInSafeObservation = "",
                                                       IsNearMiss = u.IsNearMiss == false ? "No" : "Yes",
                                                       UniquelyRejected = "No",
                                                       PotentialZeto = p.PotentialZeto.ZetoDescription,
                                                       IllnessInjuiry = "No",
                                                       FireExplosion = "No",
                                                       LOPC = "No",
                                                       ActionTaken = p.CorrectionImmediateAction,
                                                       LocationId = u.LocationId,
                                                       ReporterId = u.ReporterId,
                                                       SuperiorEmail = p.SuperiorEmail
                                                   }).ToList();

                uaucPotentialZetoEmailQuery.RemoveAll(p => p.BuId == null);

                var buIds = uaucPotentialZetoEmailQuery.Where(b => b != null).Select(u => u.BuId).Distinct().ToList();

                var listUaucPotentialZetoEmailViewModel = new List<List<UAUCPotentialZetoEmailViewModel>>();

                foreach (var buId in buIds)
                {
                    var uaucPotentialZetoEmailViewModels = new List<UAUCPotentialZetoEmailViewModel>();
                    var endorsereEmails = new List<string>();
                    var reporterEmails = new List<string>();
                    var superiorEmails = new List<string>();

                    uaucPotentialZetoEmailViewModels = uaucPotentialZetoEmailQuery.Where(l => l.BuId == buId).ToList();

                    var locationIdBelongBuIds = uaucPotentialZetoEmailViewModels.Select(u => u.LocationId).Distinct().ToList();

                    foreach (var locationId in locationIdBelongBuIds)
                    {
                        var endorserRoleGroupPropertyId = unitOfWork.MDRoleGroupPropertyRepository.GetQuery()
                        .Where(rg => rg.RoleId == endorserRoleId && rg.MDLocationId == locationId && rg.IsActive).Select(x => x.Id).FirstOrDefault();

                        var endorsereEmail = unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery().Where(rgu =>
                                rgu.RoleGroupPropertyId == endorserRoleGroupPropertyId && rgu.IsActive).Select(rgu => rgu.User.Email).ToList();

                        endorsereEmails.AddRange(endorsereEmail);
                    }

                    foreach (var uaucPotentialZetoEmailViewModel in uaucPotentialZetoEmailViewModels)
                    {
                        var reporterEmail = unitOfWork.UserRepository.GetQuery().Where(u => u.Id == uaucPotentialZetoEmailViewModel.ReporterId).Select(u => u.Email).FirstOrDefault();
                        if (!string.IsNullOrEmpty(reporterEmail))
                        {
                            reporterEmails.Add(reporterEmail);
                        }
                    }

                    endorsereEmails = endorsereEmails.Distinct().ToList();

                    reporterEmails = uaucPotentialZetoEmailViewModels.Select(u => u.ReporterEmail).Distinct().ToList();

                    superiorEmails = uaucPotentialZetoEmailViewModels.Select(u => u.SuperiorEmail).Distinct().ToList();

                    var listCCEmail = reporterEmails.Concat(superiorEmails);
                    var uaucNearRepeatsAndDuplicateTemplate = await GenerateNearRepeatAndDuplicateTemplate(uaucPotentialZetoEmailViewModels);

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

        public async Task<PotentialZetoViolationTemplateViewModel> GenerateNearRepeatAndDuplicateTemplate(List<UAUCPotentialZetoEmailViewModel> request)
        {
            // Get template file petential zeto
            string petentialZetoViolationAppSettingTemplatePath = ConfigurationManager.AppSettings.Get(Constant.Configuration.PotentialZetoViolationsTemplatePath);
            string defaultTemplatePath = "~/Areas/Data/[Group,Bu,Location]_ZetoViolations_[extractdate].xlsx";
            string petentialZetoViolationTemplatePath = !string.IsNullOrEmpty(petentialZetoViolationAppSettingTemplatePath) ? petentialZetoViolationAppSettingTemplatePath : defaultTemplatePath;

            if (string.IsNullOrEmpty(petentialZetoViolationAppSettingTemplatePath))
                throw new Exception("No near repeats and duplicate file is found");

            var usersExportAbsoluteUrl = HttpContext.Current.Server.MapPath(petentialZetoViolationAppSettingTemplatePath);
            if (!File.Exists(usersExportAbsoluteUrl))
                throw new Exception("No near repeats and duplicate file is found");

            using (var fileStream = File.OpenRead(usersExportAbsoluteUrl))
            using (var memoryStream = new MemoryStream())
            {
                fileStream.CopyTo(memoryStream);
                memoryStream.Seek(0, SeekOrigin.Begin);
                var bytes = memoryStream.ToArray();

                bytes = await PrepareUsersExport(memoryStream, request);

                var exportUsersTemplateResult = new PotentialZetoViolationTemplateViewModel();
                exportUsersTemplateResult.Content = bytes;
                exportUsersTemplateResult.FileName = "PETRONAS GROUP_ZetoViolations" + "_" + DateTime.Now.ToString("yyyy-MM-dd");

                return exportUsersTemplateResult;
            }
        }

        protected virtual async Task<byte[]> PrepareUsersExport(MemoryStream memoryStream, List<UAUCPotentialZetoEmailViewModel> request)
        {
            using (var xlWorkbook = new XLWorkbook(memoryStream))
            using (var designatedMemoryStream = new MemoryStream())
            {
                var downstreamWorksheet = xlWorkbook.Worksheet(UAUCPotentialZetoContains.DownstreamSheet);
                var gneWorksheet = xlWorkbook.Worksheet(UAUCPotentialZetoContains.GNESheet);
                var klccuhWorksheet = xlWorkbook.Worksheet(UAUCPotentialZetoContains.KLCCUHheet);
                var miscWorksheet = xlWorkbook.Worksheet(UAUCPotentialZetoContains.MISCSheet);
                var othersWorksheet = xlWorkbook.Worksheet(UAUCPotentialZetoContains.OthersSheet);
                var pdtWorksheet = xlWorkbook.Worksheet(UAUCPotentialZetoContains.PDTSheet);
                var propertyWorksheet = xlWorkbook.Worksheet(UAUCPotentialZetoContains.PropertySheet);
                var upstreamWorksheet = xlWorkbook.Worksheet(UAUCPotentialZetoContains.UpstreamSheet);

                var dbContext = new PetronasDbContext();
                IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, dbContext, null);

                // Add data into Downstream work sheet
                if (request[0].BusinessUnit == UAUCPotentialZetoContains.DownstreamSheet)
                {
                    AddData(request, downstreamWorksheet);
                }

                // Add data into GNE work sheet
                if (request[0].BusinessUnit == UAUCPotentialZetoContains.GNESheet)
                {
                    AddData(request, gneWorksheet);
                }

                // Add data into KLCCUH work sheet
                if (request[0].BusinessUnit == UAUCPotentialZetoContains.KLCCUHheet)
                {
                    AddData(request, klccuhWorksheet);
                }

                // Add data into MISC work sheet
                if (request[0].BusinessUnit == UAUCPotentialZetoContains.MISCSheet)
                {
                    AddData(request, miscWorksheet);
                }

                // Add data into Others work sheet
                if (request[0].BusinessUnit == UAUCPotentialZetoContains.OthersSheet)
                {
                    AddData(request, othersWorksheet);
                }

                // Add data into PD&T work sheet
                if (request[0].BusinessUnit == UAUCPotentialZetoContains.PDTSheet)
                {
                    AddData(request, pdtWorksheet);
                }

                // Add data into Property work sheet
                if (request[0].BusinessUnit == UAUCPotentialZetoContains.PropertySheet)
                {
                    AddData(request, propertyWorksheet);
                }

                // Add data into Upstream work sheet
                if (request[0].BusinessUnit == UAUCPotentialZetoContains.UpstreamSheet)
                {
                    AddData(request, upstreamWorksheet);
                }

                xlWorkbook.SaveAs(designatedMemoryStream);
                return designatedMemoryStream.ToArray();
            }
        }

        private void AddData(List<UAUCPotentialZetoEmailViewModel> potentialZetoViolationsEmails, IXLWorksheet worksheet)
        {
            var currentRow = worksheet.FirstRow().RowBelow();
            foreach (var potentialZetoViolationsEmail in potentialZetoViolationsEmails)
            {
                // Parse DateTime to string
                var observationDate = potentialZetoViolationsEmail.ObservationDate.HasValue ? potentialZetoViolationsEmail.ObservationDate.Value.ToString("MM-dd-yyyy") : "";
                var observationTime = potentialZetoViolationsEmail.ObservationTime.HasValue ? potentialZetoViolationsEmail.ObservationTime.Value.ToString("HH:mm:ss tt") : "";
                var submissionDate = potentialZetoViolationsEmail.SubmissionDate.HasValue ? potentialZetoViolationsEmail.SubmissionDate.Value.ToString("MM-dd-yyyy") : "";
                var rejectedDate = potentialZetoViolationsEmail.RejectedDate.HasValue ? potentialZetoViolationsEmail.RejectedDate.Value.ToString("MM-dd-yyyy") : "";

                potentialZetoViolationsEmail.OPU = unitOfWork.MDEnterpriseRepository.GetQuery().Where(e => e.Id == potentialZetoViolationsEmail.MdEnterpriseId).Select(e => e.Name).FirstOrDefault();

                // Add data
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.ReportNo).SetValue(potentialZetoViolationsEmail.ReportNo);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.Observation).SetValue(potentialZetoViolationsEmail.Observation);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.ObservationType).SetValue(potentialZetoViolationsEmail.ObservationType);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.Classification).SetValue(potentialZetoViolationsEmail.Classification);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.Description).SetValue(potentialZetoViolationsEmail.Description);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.StopWork).SetValue(potentialZetoViolationsEmail.StopWork);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.SWALevel).SetValue(potentialZetoViolationsEmail.SWALevel);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.SWACategory).SetValue(potentialZetoViolationsEmail.SWACategory);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.SWAPermitNo).SetValue(potentialZetoViolationsEmail.SWAPermitNo);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.ReporterName).SetValue(potentialZetoViolationsEmail.ReporterName);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.Company).SetValue(potentialZetoViolationsEmail.CompanyName);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.Department).SetValue(potentialZetoViolationsEmail.Department);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.ObservationDate).SetValue(observationDate);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.ObservationTime).SetValue(observationTime);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.SubmissionDate).SetValue(submissionDate);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.BusinessUnit).SetValue(potentialZetoViolationsEmail.BusinessUnit);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.OPU).SetValue(potentialZetoViolationsEmail.OPU);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.ParentLocation).SetValue(potentialZetoViolationsEmail.ParentLocation);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.Location).SetValue(potentialZetoViolationsEmail.LocationName);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.ExactLocation).SetValue(potentialZetoViolationsEmail.ExactLocation);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.ReportStatus).SetValue(potentialZetoViolationsEmail.ReportStatus);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.EndorserName).SetValue(potentialZetoViolationsEmail.EndorserName);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.Activity).SetValue(potentialZetoViolationsEmail.Activity);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.RejectedDate).SetValue(rejectedDate);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.ReasonForRejection).SetValue(potentialZetoViolationsEmail.ReasonForRejection);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.IsNearRepeats).SetValue(potentialZetoViolationsEmail.IsNearMiss);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.IsDuplicate).SetValue(potentialZetoViolationsEmail.IsDuplicate);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.TrendingInSafeObservation).SetValue(potentialZetoViolationsEmail.TrendingInSafeObservation);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.IsNearMiss).SetValue(potentialZetoViolationsEmail.IsNearMiss);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.UniquelyRejected).SetValue(potentialZetoViolationsEmail.UniquelyRejected);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.PotentialZeTo).SetValue(potentialZetoViolationsEmail.PotentialZeto);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.IllnessInjuiry).SetValue(potentialZetoViolationsEmail.IllnessInjuiry);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.FireExplosion).SetValue(potentialZetoViolationsEmail.FireExplosion);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.LOPC).SetValue(potentialZetoViolationsEmail.LOPC);
                currentRow.Cell((int)PotentialZetoViolationsTemplateCells.ActionTaken).SetValue(potentialZetoViolationsEmail.ActionTaken);
                currentRow = currentRow.RowBelow();
            }
        }

        #endregion
    }
}
