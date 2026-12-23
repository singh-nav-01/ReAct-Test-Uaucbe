using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Petronas.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Petronas.Core.Model
{
    public class OrgaOpuModel
    {
        public Guid OpuId { get; set; }
        public string OpuName { get; set; }
    }

    public class OrgaUserInformationViewModel
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public bool HasImage { get; set; }

        public string UserImageUrl
        {
            get
            {
                if (HasImage)
                {
                    if (Id != Guid.Empty || !string.IsNullOrWhiteSpace(UserName))
                    {
                        string serverUrl = CommonHelper.GetServerUrl(HttpContext.Current.Request.Url);
                        if (Id != Guid.Empty)
                        {
                            return string.Format("{0}/api/v1/userImage/{1}", serverUrl, Id);
                        }
                        if (!string.IsNullOrWhiteSpace(UserName))
                        {
                            return string.Format("{0}/api/v1/userImage?userName={1}", serverUrl, UserName.Trim());
                        }
                    }
                }

                return null;
            }
        }

        [JsonConverter(typeof(ImageResolverConverter), typeof(CamelCasePropertyNamesContractResolver))]
        public byte[] ThumbnailPhoto { get; set; }

        public string DisplayName { get; set; }

        public string Email { get; set; }
        public DateTime? LastLoginDate { get; set; }

        public Guid? DirectSuperiorId { get; set; }

        public string DirectSuperiorEmail { get; set; }

        public string DirectSuperiorUserName { get; set; }

        public Guid? ActionPartySuperiorId { get; set; }

        public IEnumerable<OrgaOpuModel> ListOpus { get; set; }

        private string _OpuName;
        public string OpuName
        {
            get
            {
                if (_OpuName == null)
                {
                    if (ListOpus != null)
                    {
                        _OpuName = string.Join(", ", ListOpus.OrderBy(a => a.OpuName).Select(d => d.OpuName));
                    }
                }

                return _OpuName;
            }
            set
            {
                _OpuName = value;
            }
        }

        public bool IsActive { get; set; }
        public string StaffId { get; set; }
        public string CredentialSource { get; set; }
        public string TimeZone { get; set; }
        public bool IsSystemAdmin { get; set; }
        public string DepartmentName { get; set; }
        public string AssetDivision { get; set; }
        public string ContactNumber { get; set; }
        public string MobilePhone { get; set; }
        public string Position { get; set; }
        public string DepartmentHodName { get; set; }
        public Guid? LocationId { get; set; }
        public Guid? CredentialSourceId { get; set; }
        public bool IsVerified { get; set; }

        //Roles
        public string UserRoles
        {
            get { return ListUserRoles != null ? string.Join("; ", ListUserRoles) : string.Empty; }
        }

        public IEnumerable<string> ListUserRoles { get; set; }
        public IEnumerable<Guid> ListUserRoleIds { get; set; }
        public List<Guid> OpuIds { get; set; }
        public string Company { get; set; }
        public string Section { get; set; }
        public Guid? JobGradeId { get; set; }
        public Guid? SalaryGradeId { get; set; }
        public int? TotalWorkingExperience { get; set; }
        public int? WorkingExperienceInPetronas { get; set; }
    }
}
