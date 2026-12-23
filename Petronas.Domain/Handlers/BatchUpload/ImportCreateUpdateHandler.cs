using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.BatchUpload;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Model.Entities;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.BatchUpload
{
    public class ImportCreateUpdateHandler : BaseHandler, ICommandHandler<ImportCreateUpdateCommand, bool>
    {
        private readonly PetronasUserManager _userManager;
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;

        public ImportCreateUpdateHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IApplicationSignInManager signInManager,
            IComponentContext componentContext) : base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _componentContext = componentContext;
        }

        #region Hanlder

        public async Task<bool> ExecuteAsync(ImportCreateUpdateCommand request)
        {
            try
            {
                foreach (var updateItem in request.LstImport)
                {
                    #region create
                    var checklist = new MDCheckList();
                    var checklistIds = new List<Guid>();
                    var activityId = Guid.Empty;
                    var activityIds = new List<Guid>();
                    var mdSWACategoryId = Guid.Empty;
                    var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
                    var observationDateTime = Convert.ToDateTime(updateItem.ObservationDateTime);
                    var userReporter = new UserInformationViewModel();
                    if (updateItem.PetronasStaff == "Yes" && updateItem.RegisteredUser == "Yes")
                    {
                        userReporter = await unitOfWork.UserRepository.GetQuery()
                            .Where(c => c.Email == updateItem.Reporter)
                            .Select(c => new UserInformationViewModel
                            {
                                Id = c.Id,
                                UserName = c.UserName,
                                DisplayName = c.DisplayName,
                            })
                            .FirstOrDefaultAsync();
                    }

                    var endorserUser = new UserInformationViewModel();
                    if (!string.IsNullOrEmpty(updateItem.Endorser))
                    {
                        endorserUser = await unitOfWork.UserRepository.GetQuery(c => c.Email == updateItem.Endorser)
                            .Select(c => new UserInformationViewModel
                            {
                                Id = c.Id,
                                UserName = c.UserName
                            })
                            .FirstOrDefaultAsync();
                    }

                    // Get Level Id
                    var levelId = unitOfWork.EnumerationItemRepository.GetQuery(true).Where(e => e.Name == updateItem.Level).Select(e => e.Id).FirstOrDefault();

                    // Get Resumption Authority 
                    var resumptionAuthority = new UserInformationViewModel();
                    if (!string.IsNullOrEmpty(updateItem.ResumptionAuthority))
                    {
                        resumptionAuthority = await unitOfWork.UserRepository.GetQuery().Where(c => c.Email == updateItem.ResumptionAuthority)
                            .Select(c => new UserInformationViewModel
                            {
                                Id = c.Id,
                                UserName = c.UserName
                            })
                            .FirstOrDefaultAsync();
                    }

                    //Get ActivityId
                    activityId = unitOfWork.MDActivityRepository.GetQuery(true).Where(a => a.Name.Contains(updateItem.Activity) && a.MDEnterpriseId == opuId).Select(a => a.Id).FirstOrDefault();

                    //// Get sponsoringDepartmentId
                    //var departmentId = unitOfWork.MDLocationRepository.GetQuery(true).Where(s => s.Name == updateItem.SponsoringDepartment && s.MDEnterpriseId == opuId).Select(s => s.Id).FirstOrDefault();

                    // Get OracleCompany
                    OracleCompanyTempModel oracleCompanyObj = null;
                    if (!string.IsNullOrEmpty(updateItem.OracleCompany))
                    {
                        oracleCompanyObj = await unitOfWork.OracleCompanyRepository.GetQuery(d => d.Name == updateItem.OracleCompany)
                           .Select(d => new OracleCompanyTempModel()
                           {
                               Oid = d.Oid,
                               Name = d.Name
                           })
                           .FirstOrDefaultAsync();
                    }

                    var locationValue = updateItem.Location
                            .Split(new[] { ">" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                    var lastLocationValue = locationValue.Last().Trim();

                    var locationId = unitOfWork.MDLocationRepository.GetQuery().Where(l => l.Name == lastLocationValue && l.MDEnterpriseId == opuId).Select(l => l.Id).FirstOrDefault();

                    // Get CompanyId
                    var companyId = unitOfWork.MDLocationRepository.GetQuery().Where(l =>
                        l.IsActive && l.LocationType.Name.Equals(Constant.LocationType.Department,
                            StringComparison.InvariantCultureIgnoreCase) && l.MDEnterpriseId == opuId
                            && l.Name == updateItem.Company).Select(l => l.Id).FirstOrDefault();

                    mdSWACategoryId = unitOfWork.MDSWACategoryRepository.GetQuery().Where(c => c.Name == updateItem.SWACategory && c.IsActive).Select(c => c.Id).FirstOrDefault();

                    var entity = new UAUCReport();

                    entity.Id = Guid.NewGuid();
                    entity.IsSubmitOwnReport = updateItem.PetronasStaff != "Yes" ? false : true;

                    if (!unitOfWork.MDEnterpriseUserMappingRepository.GetQuery().Any(t =>
                        t.MDEnterpriseId == opuId && userReporter.Id != Guid.Empty && userReporter.Id == t.UserId))
                    {
                        entity.IsSubmitOwnReport = false;
                    }

                    entity.IsRegisteredUser = updateItem.RegisteredUser == "Yes";
                    //if (departmentId != Guid.Empty)
                    //{
                    //    entity.SponsoringDepartmentId = departmentId;
                    //}
                    //entity.Department = updateItem.Department;
                    if (oracleCompanyObj != null)
                    {
                        entity.CompanyOid = oracleCompanyObj.Oid;
                        entity.OracleCompanyName = oracleCompanyObj.Name;
                        entity.Department = oracleCompanyObj.Name;
                    }

                    entity.ObservationDateTime = observationDateTime;
                    entity.ExactLocation = updateItem.ExactLocation;
                    entity.Observation = updateItem.Observation;
                    entity.HazardDescription = updateItem.HazardDescription;
                    entity.IsNearMiss = false;
                    entity.CorrectionImmediateAction = updateItem.CorrectionImmediateAction;
                    entity.CorrectionImmediateActionStatusId = Guid.Empty;
                    if (endorserUser != null && endorserUser.Id != Guid.Empty)
                    {
                        entity.EndorserUserName = UserHelper.UserNameWithoutDomain(endorserUser.UserName);
                        entity.EndorserUserId = endorserUser.Id;
                    }
                    entity.WorkflowInstanceId = Guid.Empty;
                    entity.HasSubmittedAllFindings = false;
                    entity.IsProcessSafety = false;
                    entity.StopWork = updateItem.StopWork == "Yes" ? true : false;
                    entity.ActionTaken = updateItem.CorrectionImmediateAction;
                    entity.IsExternalReporter = false;
                    entity.MDEnterpriseId = opuId;
                    entity.IsSyncFromUhse = false;
                    if (levelId != Guid.Empty)
                    {
                        entity.LevelId = levelId;
                    }
                    entity.PtwRelated = updateItem.PTWRelated == "Yes" ? true : false;
                    entity.PtwNumber = updateItem.PTWNumber;
                    if (resumptionAuthority != null)
                    {
                        entity.ResumptionAuthorityId = resumptionAuthority.Id;
                    }
                    entity.ActivityPerformedBy = updateItem.ActivityPerformedBy;
                    if (locationId != Guid.Empty)
                        entity.LocationId = locationId;

                    entity.TypeOfSubmission = entity.IsSubmitOwnReport
                        ? Constant.UAUC.SubmitReportType.SubmitOwnReport
                        : Constant.UAUC.SubmitReportType.SubmitOnBehalf;

                    entity.Company = updateItem.Company;
                    entity.Remark = updateItem.Remark;

                    if (entity.EndorserUserId.HasValue)
                    {
                        var isInRole = await _userManager.IsInRoleAsync(entity.EndorserUserId.Value, Constant.UserRole.UAUCEndorser);

                        if (!isInRole)
                        {
                            await UserHelper.AddUserRole(unitOfWork, entity.EndorserUserId.Value, Constant.UserRole.UAUCEndorser);
                        }

                        await UserHelper.AddEnterpriseUserMapping(unitOfWork, entity.EndorserUserId.Value, opuId);
                        await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, Constant.UserRole.UAUCEndorser, entity.EndorserUserId.Value, opuId);
                    }

                    if (!entity.IsSubmitOwnReport)
                    {
                        entity.ReporterId = _signInManager.CurrentUserId;
                        entity.Reporter = updateItem.Reporter;
                        entity.Department = string.Empty;
                    }

                    if (entity.IsSubmitOwnReport && entity.IsRegisteredUser)
                    {
                        entity.ReporterId = userReporter.Id;
                        entity.Reporter = UserHelper.UserNameWithoutDomain(userReporter.DisplayName);
                    }

                    if (!entity.IsSubmitOwnReport && !entity.IsRegisteredUser)
                    {
                        entity.ReporterId = null;
                        entity.Reporter = updateItem.Reporter;
                    }

                    entity.IsStaff = entity.ReporterId.HasValue && await unitOfWork.UserRepository
                        .GetQuery(t => t.Id == entity.ReporterId.Value && t.CredentialSourceId.HasValue).AnyAsync();

                    if (!string.IsNullOrEmpty(updateItem.IsUnsafeAct))
                    {
                        entity.IsUnsafeAct = true;
                        entity.IsUnsafeCondition = false;
                        entity.IsSafeAct = false;
                        entity.HazardClassification = Constant.UAUC.HazardClassification.UnsafeAct;
                        var checklistName = updateItem.IsUnsafeAct
                            .Split(new[] { ":" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                        var lastChecklistName = checklistName.Last().Trim();
                        checklist = unitOfWork.MDCheckListRepository.GetQuery().FirstOrDefault(c =>
                            c.NewMdEnterpriseId == opuId &&
                            c.Name == lastChecklistName &&
                            c.Type.Contains(Constant.UAUC.EnumerationItemName.HazardClassification.UnsafeAct));
                    }

                    if (!string.IsNullOrEmpty(updateItem.IsUnsafeCondition))
                    {
                        entity.IsUnsafeAct = false;
                        entity.IsUnsafeCondition = true;
                        entity.IsSafeAct = false;
                        entity.HazardClassification = Constant.UAUC.HazardClassification.UnsafeCondition;
                        var checklistName = updateItem.IsUnsafeCondition
                            .Split(new[] { ":" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                        var lastChecklistName = checklistName.Last().Trim();
                        checklist = unitOfWork.MDCheckListRepository.GetQuery().FirstOrDefault(c =>
                            c.NewMdEnterpriseId == opuId &&
                            c.Name == lastChecklistName &&
                            c.Type.Contains(Constant.UAUC.EnumerationItemName.HazardClassification.UnsafeCondition));
                    }

                    if (!string.IsNullOrEmpty(updateItem.SafeAct))
                    {
                        entity.IsUnsafeAct = false;
                        entity.IsUnsafeCondition = false;
                        entity.IsSafeAct = true;
                        entity.HazardClassification = Constant.UAUC.HazardClassification.SafeAct;
                        var checklistName = updateItem.SafeAct
                            .Split(new[] { ":" }, StringSplitOptions.RemoveEmptyEntries).ToList();
                        var lastChecklistName = checklistName.Last().Trim();
                        checklist = unitOfWork.MDCheckListRepository.GetQuery().FirstOrDefault(c =>
                            c.NewMdEnterpriseId == opuId &&
                            c.Name == lastChecklistName &&
                            c.Type.Contains(Constant.UAUC.EnumerationItemName.HazardClassification.SafeAct));
                    }

                    if (mdSWACategoryId != Guid.Empty)
                    {
                        entity.MDSWACategoryId = mdSWACategoryId;
                    }

                    // set Process Area
                    if (entity.LocationId != Guid.Empty && entity.LocationId != null)
                    {
                        var locationByEnterprise = unitOfWork.MDLocationRepository.GetQuery(false).Where(x => x.MDEnterpriseId == opuId).ToList();
                        var entityLocation = locationByEnterprise.Where(x => x.Id == entity.LocationId).FirstOrDefault();
                        entity.IsProcessArea = GetLocationProcessArea(locationByEnterprise, entityLocation);

                    }

                    var opu = await unitOfWork.MDEnterpriseRepository.GetQuery().Where(t => t.Id == opuId).FirstOrDefaultAsync();

                    if (checklist != null)
                    {
                        entity.Checklist = checklist.Name;
                    }

                    AutoGenerateHelper.UpdateUaucNumber(unitOfWork, opu.AcronymName, entity, opuId, opu.UhseTenantId);

                    #endregion

                    //update activity
                    if (!string.IsNullOrEmpty(updateItem.IsUnsafeAct))
                    {
                        activityIds.Add(activityId);
                        if (activityIds != null && activityIds.Any())
                        {
                            await UaucReportActivityHelper.CreateUpdateUAUCReportActivity(unitOfWork, entity.Id, activityIds);
                        }
                    }

                    if (string.IsNullOrEmpty(updateItem.Remarks))
                    {
                        if (checklist != null)
                        {
                            checklistIds.Add(checklist.Id);
                        }
                        await UaucReportCheckListHelper.CreateUpdateUAUCReportCheckList(unitOfWork, entity.Id, checklistIds);
                    }
                    else
                    {
                        var checkListWithRemark = new CheckListWithRemarkCommand();
                        var checkListWithRemarks = new List<CheckListWithRemarkCommand>();
                        if (checklist != null)
                        {
                            checkListWithRemark.Id = checklist.Id;
                            checkListWithRemark.RemarkOthersCheckList = updateItem.Remarks;
                            checkListWithRemarks.Add(checkListWithRemark);
                        }
                        await UaucReportCheckListHelper.CreateUpdateUAUCReportCheckListWithRemark(unitOfWork, entity.Id, checkListWithRemarks);
                    }

                    var wflState = Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed;
                    if (entity.IsUnsafeCondition)
                    {
                        wflState = Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.PendingEndorsement;
                    }

                    var wfBase = new WorkflowConfigurationBase(_componentContext);
                    await wfBase.StateInvokedManually(
                        WorkflowConfigurationConstant.WorkflowName.UAUCReport, wflState, entity.Id,
                        new WorkflowExecutionParam
                        {
                            UpdatingData = entity,
                            Title = entity.Observation,
                            ReferenceNo = entity.ReportNo,
                            RecordId = entity.Id,
                            IsIntegration = true,
                            TriggerByDisplayName = _signInManager.CurrentUserName,
                            OnPostCommandExecution = (recordId, wfCommand, state) =>
                            {
                                entity.Status = state.DisplayName;
                                return "";
                            }
                        });
                    await unitOfWork.SaveChangesAsync();
                }

                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
        }
        #endregion

        #region Methods

        // Get Location IsProcessArea
        private bool? GetLocationProcessArea(List<MDLocation> locationByEnterprise, MDLocation currentLocation)
        {
            if (currentLocation.IsProcessArea != null)
            {
                return currentLocation.IsProcessArea;
            }

            if (currentLocation.LocationParentId == null)
            {
                return null;
            }

            currentLocation = locationByEnterprise.Where(location => location.Id == currentLocation.LocationParentId).FirstOrDefault();

            return GetLocationProcessArea(locationByEnterprise, currentLocation);
        }
        #endregion
    }
}
