using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Petronas.Core.Helpers;

namespace Petronas.Data.Managers
{
    public class UserInformationViewModel
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        [JsonConverter(typeof(ImageResolverConverter), typeof(CamelCasePropertyNamesContractResolver))]
        public byte[] ThumbnailPhoto { get; set; }

        public string DisplayName { get; set; }

        public string Email { get; set; }
        public DateTime? LastLoginDate { get; set; }

        public bool IsActive { get; set; }
        public string CredentialSource { get; set; }
        public bool IsSystemAdmin { get; set; }
        public Guid? CredentialSourceId { get; set; }

        public string Pin { get; set; }
        public Guid? SuperiorLevel1 { get; set; }

        //Roles
        public string UserRoles
        {
            get { return ListUserRoles != null ? string.Join("; ", ListUserRoles) : string.Empty; }
        }

        public IEnumerable<string> ListUserRoles { get; set; }
        public IEnumerable<Guid> ListUserRoleIds { get; set; }
        public IEnumerable<Guid> OpuIds { get; set; }
        public IEnumerable<OpuModel> ListOpus { get; set; }
        public Guid? LastLoginEnterpriseId { get; set; }

        public string CompanyOid { get; set; }
        public string OracleCompanyName { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? SubDepartmentId { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class OpuModel
    {
        public Guid OpuId { get; set; }
        public string OpuName { get; set; }
    }
}