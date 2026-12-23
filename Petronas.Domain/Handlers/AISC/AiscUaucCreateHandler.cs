using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.ViewModel;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.AISC;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.AISC
{
    public class AiscUaucCreateHandler : BaseHandler, ICommandHandler<AiscUaucCreateCommand, AppResult<Guid>>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        private readonly IStorageUnitOfWork _storageUnitOfWork;

        public AiscUaucCreateHandler(IPetronasUnitOfWork unitOfWork,
            IComponentContext componentContext,
            IApplicationSignInManager signInManager,
            IStorageUnitOfWork storageUnitOfWork) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
            _storageUnitOfWork = storageUnitOfWork;
        }

        public bool Execute(AiscUaucCreateCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<AppResult<Guid>> ExecuteAsync(AiscUaucCreateCommand request)
        {
            var validateResult = await new AiscUaucCreateValidator().ValidateAsync(request);
            var errors = await Validate(request);
            if (!validateResult.IsValid)
            {
                errors.AddRange(validateResult.Errors.Select(t => t.ErrorMessage));
            }

            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
            var checkEnterpriseAisc = unitOfWork.MDEnterpriseRepository.GetQuery()
                .Any(x => x.Id == opuId && x.EnterpriseByTypeMenu.ToLower().Contains(Constant.EnterpriseTypeMenu.AiscMenu.ToLower()));

            if (!checkEnterpriseAisc)
            {
                errors.Add("OpuId is not in AISC list");
            }

            if (errors.Any())
            {
                return new AppResult<Guid>(errors);
            }

            var entity = new Model.Entities.UAUCReport
            {
                Id = Guid.NewGuid(),
                IsSubmitOwnReport = true,
                TypeOfSubmission = Constant.UAUC.SubmitReportType.SubmitOwnReport,
                IsRegisteredUser = true,
                ObservationDateTime = request.ObservationDateTime,
                ExactLocation = request.ExactLocation,
                Observation = request.Observation,
                HazardDescription = Constant.UAUC.HazardClassification.UnsafeAct,
                HazardClassification = Constant.UAUC.HazardClassification.UnsafeAct,
                IsNearMiss = false,
                CorrectionImmediateAction = request.CorrectionImmediateAction,
                HasSubmittedAllFindings = false,
                IsProcessSafety = request.IsProcessSafety,
                StopWork = request.StopWork,
                SponsoringDepartmentId = request.DepartmentId,
                IsExternalReporter = false,
                MDEnterpriseId = opuId,
                IsSyncFromUhse = false,
                IsFromMobile = false,
                IsOfflineMode = false,
                ActivityPerformedBy = request.ActivityPerformedBy,
                NumberOfPeopleObserved = request.NumberOfPeopleObserved,
                Company = request.Company,
                LocationId = request.LocationId,
                AiscObservationSource = !string.IsNullOrWhiteSpace(request.AiscObservationSource) ? request.AiscObservationSource : "AISC Integration",
                AiscAttachment = request.AiscAttachment
            };

            if (opuId != Guid.Empty)
            {
                entity.BuId =
                    EnterpriseLocationHelper.GetHigherIdByLowerLevelId(unitOfWork, opuId,
                        Constant.EnterpriseType.BusinessUnit);
            }

            if (entity.IsSubmitOwnReport)
            {
                var enterprise = unitOfWork.MDEnterpriseRepository.GetQuery().FirstOrDefault(x => x.Id == opuId);
                if (enterprise != null && enterprise.AcronymName == Constant.AISC.EnterprisePrsb)
                {
                    var asicUser = unitOfWork.UserRepository.GetQuery(x => x.DisplayName == Constant.AISC.UserName).FirstOrDefault();
                    if (asicUser != null)
                    {
                        entity.ReporterId = asicUser.Id;
                        entity.Reporter = UserHelper.UserNameWithoutDomain(asicUser.UserName);
                    }
                }
                else
                {
                    entity.ReporterId = _signInManager.CurrentUserId;
                    entity.Reporter = UserHelper.UserNameWithoutDomain(_signInManager.CurrentUserName);
                }

            }

            entity.IsUnsafeAct = false;
            entity.IsUnsafeCondition = false;
            entity.IsWFH = false;
            entity.IsSafeAct = false;

            switch (entity.HazardClassification)
            {
                case Constant.UAUC.HazardClassification.SafeAct:
                    entity.IsSafeAct = true;
                    break;
                case Constant.UAUC.HazardClassification.SafeObservation:
                    entity.IsSafeAct = true;
                    break;
                case Constant.UAUC.HazardClassification.UnsafeAct:
                    entity.IsUnsafeAct = true;
                    break;

                case Constant.UAUC.HazardClassification.UnsafeCondition:
                    entity.IsUnsafeCondition = true;
                    break;

                case Constant.UAUC.HazardClassification.WorkFromHome:
                    entity.IsWFH = true;

                    var locationHome = unitOfWork.MDLocationRepository
                        .GetQuery().FirstOrDefault(l => l.Name == "Home" && l.MDEnterpriseId == opuId);

                    if (locationHome != null)
                    {
                        entity.LocationId = locationHome.Id;
                    }

                    break;
            }

            var opu = await unitOfWork.MDEnterpriseRepository.GetQuery().Where(t => t.Id == opuId)
                .FirstOrDefaultAsync();

            if (request.ChecklistIds != null)
            {
                var lstChecklistObjs = unitOfWork.MDCheckListRepository
                    .GetQuery(t => request.ChecklistIds.Contains(t.Id))
                    .Select(t => new
                    {
                        Name = t.Name,
                        ParentName = t.Parent.Name
                    })
                    .OrderBy(t => t.Name)
                    .ToList();

                entity.Checklist = string.Join(";", lstChecklistObjs.Select(d => d.Name));
                var listParentChecklist = lstChecklistObjs.Where(d => !string.IsNullOrEmpty(d.ParentName))
                    .Select(d => d.ParentName).Distinct().ToList();
                if (listParentChecklist.Any())
                    entity.ParentChecklistNames = $";{string.Join("; ", listParentChecklist)};";
                else
                    entity.ParentChecklistNames = null;
            }

            AutoGenerateHelper.UpdateUaucNumber(unitOfWork, opu.AcronymName, entity, opuId, opu.UhseTenantId);

            // Update Hazard Classification

            if (entity.ReporterId != null)
            {
                entity.IsStaff = unitOfWork.UserRepository.GetQueryWithInactive(d => d.Id == entity.ReporterId)
                    .Any(d => d.CredentialSourceId != null);
            }

            //update checklist
            if (request.ChecklistIds != null && request.ChecklistIds.Any())
            {
                await UaucReportCheckListHelper.CreateUpdateUAUCReportCheckList(unitOfWork, entity.Id,
                    request.ChecklistIds);
            }

            //update activity
            if (request.ActivityIds != null && request.ActivityIds.Any())
            {
                await UaucReportActivityHelper.CreateUpdateUAUCReportActivity(unitOfWork, entity.Id,
                    request.ActivityIds);
                var listActivityNames = unitOfWork.MDActivityRepository
                    .GetQuery(d => request.ActivityIds.Contains(d.Id)).Select(d => d.Name).ToList();
                if (listActivityNames.Any())
                    entity.ActivityNames = $";{string.Join("; ", listActivityNames)};";
            }

            if (request.Attachments != null && request.Attachments.Any())
            {
                foreach (var attachment in request.Attachments)
                {
                    var attachmentId = Guid.NewGuid();
                    var isUploadBlob = await BlobStorageHelper.CreateStorageBlobAsync(entity.Id, attachmentId,
                        Convert.FromBase64String(attachment.FileContent));

                    var entityAttachment = new StorageAttachment
                    {
                        Id = attachmentId,
                        AttachmentType = Constant.AttachmentType.DOCUMENT,
                        DocumentName = attachment.FileName,
                        DocumentType = StringFormatHelper.GetDocumentType(attachment.FileExtension),
                        FileName = attachment.FileName,
                        //ContentFile = Convert.FromBase64String(request.FileContentBase64),
                        Extension = attachment.FileExtension,
                        Mime = StringFormatHelper.GetFileType(attachment.FileExtension),
                        ReferenceId = entity.Id,
                        //IsDeleTable = request.IsDeletable,
                        ReferenceType = "iP.Products.Models.UAUC.Entities.UAUCReport",
                        IsAzureBlob = isUploadBlob,
                        ContentFile = isUploadBlob ? null : Convert.FromBase64String(attachment.FileContent),
                        InsertedById = _signInManager.CurrentUserId,
                        InsertedAt = DateTime.Now,
                        UpdatedById = _signInManager.CurrentUserId,
                        UpdatedAt = DateTime.Now,
                    };

                    _storageUnitOfWork.AttachmentRepository.Add(entityAttachment);
                }

                await _storageUnitOfWork.SaveChangesAsync();
            }

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            await wfBase.StateInvokedManually(Constant.UAUC.WorkflowConfigurationName.UAUCReport,
                Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed, entity.Id, new WorkflowExecutionParam
                {
                    RecordId = entity.Id,
                    UpdatingData = entity,
                    Title = entity.Observation,
                    ReferenceNo = entity.ReportNo,
                    OnPostCommandExecution = (recordId, wfCommand, state) =>
                    {
                        entity.Status = state.DisplayName;
                        return "";
                    }
                });

            await unitOfWork.SaveChangesAsync();
            await NearRepeatHelper.SaveElement(unitOfWork, entity.Id);
            if (entity.LocationId.HasValue && !entity.IsSafeAct && !entity.IsWFH)
            {
                Task.Run(() => NearRepeatHelper.UpdateNearRepeat(unitOfWork, entity.LocationId.Value));
            }

            return new AppResult<Guid>(entity.Id);
        }

        public async Task<List<string>> Validate(AiscUaucCreateCommand request)
        {
            var errors = new List<string>();
            if (request == null)
            {
                errors.Add("Request is null");
                return errors;
            }

            if (_signInManager.ListSelectedOpuIds is null || !_signInManager.ListSelectedOpuIds.Any())
            {
                errors.Add("Please specify the ListSelectedOpuIds in header");
                return errors;
            }

            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var location = await unitOfWork.MDLocationRepository.GetByIdAsync(request.LocationId);

            if (location == null || location.IsHideForUAUC == true)
            {
                errors.Add("Location does not exist");
            }
            else if (location.MDEnterpriseId != opuId)
            {
                errors.Add("Location does not exist in current OPU");
            }
            else if (await unitOfWork.MDLocationRepository.GetQuery(t => t.LocationParentId == location.Id).AnyAsync())
            {
                errors.Add("Location must be last child");
            }

            if (request.DepartmentId.HasValue && !await unitOfWork.MDLocationRepository
                    .GetQuery(t => t.Id == request.DepartmentId && t.MDEnterpriseId == opuId && t.LocationType.Name == Constant.LocationType.Department).AnyAsync())
            {
                errors.Add("Department does not exist");
            }

            if (string.IsNullOrEmpty(request.Observation))
            {
                errors.Add("Observation can't be blank");

            }
            else if (request.Observation.Split(' ').Length < 5)
            {
                errors.Add("Observation must has more than 5 words");
            }

            if (!string.IsNullOrEmpty(request.ActivityPerformedBy))
            {
                var lstValidValues = new List<string>()
                {
                    "Contractor", "Employee", "Visitor/External"
                };
                var data = request.ActivityPerformedBy.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim());
                if (data.Any(t => !lstValidValues.Contains(t)))
                {
                    errors.Add("ActivityPerformedBy must be Contractor, Employee or Visitor/External");
                }
            }

            if (request.ActivityIds != null && request.ActivityIds.Any())
            {
                request.ActivityIds = request.ActivityIds.Distinct().ToList();
                var count = await unitOfWork.MDActivityRepository
                    .GetQuery(t => request.ActivityIds.Contains(t.Id) && t.MDEnterpriseId == opuId)
                    .CountAsync();
                if (request.ActivityIds.Count != count)
                {
                    errors.Add("There are invalid activities");
                }
            }

            if (request.ChecklistIds != null && request.ChecklistIds.Any())
            {
                request.ChecklistIds = request.ChecklistIds.Distinct().ToList();
                var count = await unitOfWork.MDCheckListRepository.GetQuery(t =>
                        request.ChecklistIds.Contains(t.Id) && t.NewMdEnterpriseId == opuId &&
                        t.Type == Constant.UAUC.HazardClassification.UnsafeAct)
                    .CountAsync();
                if (request.ChecklistIds.Count != count)
                {
                    errors.Add("There are invalid checklists");
                }
            }

            return errors;
        }
    }
}
