using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Model;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.SynchronizeUserFromOrga.MasterDataProxy;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.Services.Client;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Petronas.SynchronizeUserFromOrga.Helper
{
    public class SynchronizeUserFromOrgaHelper
    {
        //public static readonly ILog logger = LogManager.GetLogger("SyncUser");

        private IPetronasUnitOfWork _unitOfWork;

        public IPetronasUnitOfWork UnitOfWork
        {
            get
            {
                if (_unitOfWork == null)
                {
                    _unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), new UserIdentityForBackgroundJob());
                }
                return _unitOfWork;
            }
        }

        /// <summary>
        /// Storage unit of work.
        /// </summary>
        private IStorageUnitOfWork _storageUnitOfWork;

        /// <summary>
        /// Storage unit of work.
        /// </summary>
        public IStorageUnitOfWork StorageUnitOfWork => _storageUnitOfWork ?? (_storageUnitOfWork = new StorageUnitOfWork(new StorageDbContext()));

        public SynchronizeUserFromOrgaHelper()
        {

        }

        public async Task SyncUserFromOrga()
        {
            await SyncUserInformationFromOrga();
            //await SyncUserAttachmentFromAd();
        }

        private async Task SyncUserInformationFromOrga()
        {
            try
            {
                LoggerHelper.WriteLog("Sync User Information Starting...!");

                var credentialSourceList = await UnitOfWork.CredentialSourceRepository.GetQuery().Select(c => c.DomainName + "\\").ToListAsync();


                var availableCredentialIds = UnitOfWork.CredentialSourceRepository.GetQuery(t =>
                    t.ConnectionString != null && t.UserName != null && t.Password != null).Select(t => t.Id).ToList();

                string upstream = string.IsNullOrEmpty(Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"])) ? "Upstream" : Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"]);
                var opuUpstreamIds = GetListEnterpriseIdByEnterpriseNameParent(UnitOfWork, upstream);

                var users = await UnitOfWork.UserRepository.GetQuery()
                    .Where(u => u.CredentialSourceId.HasValue &&
                                availableCredentialIds.Contains(u.CredentialSourceId.Value) &&
                                u.MDEnterpriseUserMappings.All(t => !opuUpstreamIds.Contains(t.MDEnterpriseId)))
                    .ToListAsync();
                var master = GetMasterEntities();
                var vEmployeeBasicService = master.VEmployeeBasic;

                var count = 1;
                var countSync = 0;
                var total = users.Count;

                var adHelper = new AdHelper();
                foreach (var user in users)
                {
                    try
                    {
                        countSync++;
                        LoggerHelper.WriteLog($"{user.UserName}");
                        if (countSync % 200 == 0)
                        {
                            LoggerHelper.WriteLog("Already sync " + countSync + " of " + total);
                        }
                        var userName = user.UserName.Replace(string.Format(@"{0}\", user.CredentialSource.DomainName), string.Empty);

                        //if (user.CredentialSource.DomainName == ConfigurationManager.AppSettings["DefaultCredentialSource"])
                        //{
                        //    var adUserInfo = adHelper.SearchExactAd(userName, user.CredentialSource.DomainName);
                        //    if (adUserInfo == null || string.IsNullOrEmpty(adUserInfo.AccountName))
                        //    {
                        //        //UnitOfWork.UserRepository.Delete(user);
                        //        //UnitOfWork.SaveChanges();
                        //        continue;
                        //    }
                        //}
                        var vEmployeeBasicModelAd = new ADUserInfo();

                        // try to get user information from AD 
                        try
                        {
                            vEmployeeBasicModelAd =
                                adHelper.SearchExactAd(user.UserName, user.CredentialSource.DomainName, true);
                        }
                        catch
                        {
                            //LoggerHelper.WriteError(StringFormatHelper.GetErrorMessage(ex));
                        }

                        if (string.IsNullOrEmpty(vEmployeeBasicModelAd.AccountName))
                        {
                            vEmployeeBasicModelAd =
                                adHelper.SearchExactAd(user.Email, user.CredentialSource.DomainName, true);
                        }

                        if (!string.IsNullOrEmpty(vEmployeeBasicModelAd.AccountName))
                        {
                            bool isChange = false;
                            if (vEmployeeBasicModelAd.Email != null
                                && (user.Email == null
                                    || !vEmployeeBasicModelAd.Email.ToLower().Equals(user.Email.ToLower())
                                ))
                            {
                                isChange = true;
                                LoggerHelper.WriteLog(count + ") User: " + user.Id + " UserName: " + user.UserName + " -- Change Email: " + user.Email + " To: " + vEmployeeBasicModelAd.Email);
                            }
                            var oldName = string.Format("{0} {1}", user.FirstName, user.LastName).ToLower();
                            var currentName = string.Format("{0} {1}", vEmployeeBasicModelAd.Name, vEmployeeBasicModelAd.Surname).ToLower();
                            if (!oldName.Equals(currentName))
                            {
                                isChange = true;
                                LoggerHelper.WriteLog(count + ")User: " + user.Id + " UserName: " + user.UserName + " -- Change Name: " + oldName + " To: " + currentName);
                            }
                            //user.StaffId = vEmployeeBasicModel.Oid;
                            user.FirstName = vEmployeeBasicModelAd.Name;
                            user.LastName = vEmployeeBasicModelAd.Surname;
                            user.DisplayName = vEmployeeBasicModelAd.GivenName;
                            user.Email = vEmployeeBasicModelAd.Email;
                            //user.Position = vEmployeeBasicModel.PositionName;
                            user.PhoneNumber = vEmployeeBasicModelAd.PhoneNo;
                            if (vEmployeeBasicModelAd.ThumbnailPhoto != null)
                            {
                                user.ThumbnailPhoto = vEmployeeBasicModelAd.ThumbnailPhoto;
                            }

                            //get superior level 1
                            try
                            {
                                var vEmployeeBasicModel = vEmployeeBasicService
                                    .Where(eb => eb.ADUsername.ToLower() == userName.ToLower() &&
                                                 eb.StatusId == Constant.StatusActive)
                                    .FirstOrDefault();
                                if (vEmployeeBasicModel != null)
                                {
                                    var superiorId = await GetOrCreateDirectSuperiorIdBySuperiorOidAsync(
                                        credentialSourceList,
                                        vEmployeeBasicModel.SuperiorOid, vEmployeeBasicService,
                                        user.CredentialSource.DomainName, user.CredentialSourceId);
                                    if (superiorId.HasValue)
                                    {
                                        user.SuperiorLevel1 = superiorId;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                LoggerHelper.WriteError(StringFormatHelper.GetErrorMessage(ex));
                            }

                            //user.Company = vEmployeeBasicModel.CompanyName;
                            count = isChange ? (count + 1) : count;
                            user.UpdatedAt = DateTime.Now;
                            UnitOfWork.UserRepository.UpdateWithoutLog(user);
                        }
                        LoggerHelper.WriteLog("-- Succeed");
                    }
                    catch (Exception ex)
                    {
                        LoggerHelper.WriteLog(ex.Message + "User: " + user.UserName, ex);
                    }
                }
                await UnitOfWork.SaveChangesAsync();
                LoggerHelper.WriteLog("Sync User Information Stopped!");
            }
            catch (Exception ex)
            {
                LoggerHelper.WriteLog(ex.Message, ex);
            }
        }

        //private async Task SyncUserAttachmentFromAd(bool forceSyncProfilePicture = false)
        //{
        //    try
        //    {
        //        LoggerHelper.WriteLog("Sync User Attachment Starting...!");
        //        var users = await UnitOfWork.UserRepository.GetQuery()
        //            .Where(u => u.CredentialSource != null)
        //            .Select(m => new
        //            {
        //                m.Id,
        //                m.UserName,
        //                DomainName = m.CredentialSource.DomainName
        //            })
        //            .ToListAsync();

        //        var countSync = 0;
        //        var total = users.Count;
        //        foreach (var user in users)
        //        {
        //            try
        //            {
        //                countSync++;
        //                LoggerHelper.WriteLog($"{user.UserName}");
        //                if (countSync % 200 == 0)
        //                {
        //                    LoggerHelper.WriteLog("Already sync " + countSync + " of " + total);
        //                }

        //                var isDownloadProfilePicture = true;
        //                if (!forceSyncProfilePicture)
        //                {
        //                    var isExistedProfilePicture = await StorageUnitOfWork.AttachmentRepository.GetQuery()
        //                        .Where(w => w.ReferenceId == user.Id).AnyAsync();
        //                    isDownloadProfilePicture = !isExistedProfilePicture;
        //                }

        //                if (isDownloadProfilePicture)
        //                {
        //                    await InsertProfilePictureFromAd(user.DomainName, user.UserName, user.Id);
        //                }
        //                StorageUnitOfWork.SaveChanges();

        //            }
        //            catch (Exception ex)
        //            {
        //                LoggerHelper.WriteLog(ex.Message + "User: " + user.UserName, ex);
        //            }
        //        }
        //        LoggerHelper.WriteLog("Sync User Attachment Stopped!");
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerHelper.WriteLog(ex.Message, ex);
        //    }
        //}


        private async Task<Guid?> GetOrCreateDirectSuperiorIdBySuperiorOidAsync(List<string> credentialSourceList, string oid,
            DataServiceQuery<VEmployeeBasic> vEmployeeBasicService, string domainName, Guid? credentialSourceId)
        {
            if (string.IsNullOrEmpty(oid))
            {
                return null;
            }

            var vEmployeeBasicModel = vEmployeeBasicService
                            .Where(eb => eb.Oid == oid &&
                            eb.StatusId == Constant.StatusActive)
                            .FirstOrDefault();

            //need to query deleted items because AspNetUser table doesn't allow duplicated username
            var userName = $"{domainName}\\{vEmployeeBasicModel.ADUsername}";

            //
            if (credentialSourceList.Contains(userName))
            {
                return null;
            }

            var user = await UnitOfWork.UserRepository.GetQueryWithDeleted()
                .Where(w => w.UserName == userName)
                .FirstOrDefaultAsync();

            if (user != null && user.Id != Guid.Empty)
            {
                if (user.IsDeleted)
                {
                    user.IsDeleted = false;
                    UnitOfWork.UserRepository.UpdateWithoutLog(user);
                    await UnitOfWork.SaveChangesAsync();
                }

                return user.Id;
            }

            return null;

            //var entity = new ApplicationUser
            //{
            //    Id = Guid.NewGuid(),
            //    UserName = userName,
            //    FirstName = vEmployeeBasicModel.FirstName,
            //    LastName = vEmployeeBasicModel.LastName,
            //    DisplayName = $"{vEmployeeBasicModel.FirstName} {vEmployeeBasicModel.LastName}",
            //    Email = vEmployeeBasicModel.Email,
            //    CredentialSourceId = credentialSourceId,
            //    PhoneNumber = vEmployeeBasicModel.PhoneNo,
            //    LastLoginDate = null,
            //    IsActive = true,
            //    InsertedAt = DateTime.Now,
            //    InsertedById = Guid.Empty,
            //    UpdatedAt = DateTime.Now,
            //    UpdatedById = Guid.Empty,
            //    IsDeleted = false,
            //    Pin = Constant.DefaultPin,
            //};

            //UnitOfWork.UserRepository.Add(entity);
            //await UnitOfWork.SaveChangesAsync();
            //LoggerHelper.WriteLog("Add Superior User: " + entity.UserName);
            //return entity.Id;
        }

        //private async Task InsertProfilePictureFromAd(string domainName, string userName, Guid userId)
        //{
        //    var adUserInfo = new AdHelper().SearchExactAdORGA(userName, domainName, true);
        //    if (adUserInfo.ThumbnailPhoto != null)
        //    {
        //        var thumbnailAttachmentItem = new StorageAttachment
        //        {
        //            Id = Guid.NewGuid(),
        //            DocumentName = userName.ReplaceSpecialCharacters(),
        //            DocumentType = "png",
        //            FileName = userName.ReplaceSpecialCharacters() + ".png",
        //            ContentFile = adUserInfo.ThumbnailPhoto,
        //            Extension = ".png",
        //            Mime = "image/png",
        //            ReferenceId = userId,
        //            ReferenceType = typeof(ApplicationUser).FullName,
        //            IsDeleTable = false,
        //        };
        //        StorageUnitOfWork.AttachmentRepository.Add(thumbnailAttachmentItem);
        //        await StorageUnitOfWork.SaveChangesAsync();
        //    }
        //}

        #region Get Master Entities from ORGA

        private static MasterEntities GetMasterEntities()
        {
            //create by hoantq 07/03/2010
            string ID = ConfigurationManager.AppSettings["ORGACredentialUserName"];
            string password = ConfigurationManager.AppSettings["ORGACredentialPassword"];
            string domain = ConfigurationManager.AppSettings["ORGACredentialDomain"];
            string url = ConfigurationManager.AppSettings["ORGAConnectionString"];
            NetworkCredential creds = new NetworkCredential(ID, password, domain);
            MasterEntities master = new MasterEntities(new Uri(url));
            master.Credentials = creds;
            master.SendingRequest += master_SendingRequest;

            return master;
        }
        private static void master_SendingRequest(object sender, SendingRequestEventArgs e)
        {
            var authenticationToken = ConfigurationManager.AppSettings["ORGAToken"];
            e.Request.Headers.Add("token", authenticationToken);
        }

        #endregion

        public static List<Guid> GetListEnterpriseIdByEnterpriseNameParent(IPetronasUnitOfWork unitOfWork, string opuNameParent)
        {
            var enterpriseParent = unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(t => t.Name == opuNameParent).FirstOrDefault();

            if (enterpriseParent == null)
            {
                return new List<Guid>();
            }

            var enterpriseParentId = enterpriseParent.Id;

            var lstEnterpriseIds = new List<Guid>()
            {
                enterpriseParentId
            };

            var oupIds = GetChildEnterprise(unitOfWork, lstEnterpriseIds, enterpriseParentId);

            return oupIds;
        }

        private static List<Guid> GetChildEnterprise(IPetronasUnitOfWork unitOfWork, List<Guid> lstOpuIds,
            Guid ParentId)
        {
            var lstChildId = unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(l => l.EnterpriseParentId.HasValue && l.EnterpriseParentId == ParentId)
                .Select(t => t.Id)
                .ToList();

            if (lstChildId.Any())
            {
                foreach (var child in lstChildId)
                {
                    lstOpuIds.Add(child);
                    ParentId = child;
                    GetChildEnterprise(unitOfWork, lstOpuIds, child);
                }
            }

            return lstOpuIds;

        }
    }
}
