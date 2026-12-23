using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Petronas.Core.Helpers;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.User
{
    public class CreateUpdateUserViewModel
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public List<Guid> UserRoles { get; set; }
        public bool? IsActive { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool? IsSystemAdmin { get; set; }
        public string CredentialSource { get; set; }
        public Guid? CredentialSourceId { get; set; }
        public bool IsUserAdCreateNew { get; set; }
        public string CompanyOid { get; set; }
        public Guid? DepartmentId { get; set; }
        public string Pin { get; set; }
        public Guid? SuperiorLevel1 { get; set; }
        public Guid? LastLoginEnterpriseId { get; set; }
        public Guid? SubDepartmentId { get; set; }

        #region superiorLevel1
        public string SuperiorLevel1UserName { get; set; }
        public string SuperiorLevel1DisplayName { get; set; }
        public string SuperiorLevel1Email { get; set; }
        public string SuperiorLevel1FirstName { get; set; }
        public string SuperiorLevel1LastName { get; set; }
        #endregion

        [JsonConverter(typeof(ImageResolverConverter), typeof(CamelCasePropertyNamesContractResolver))]
        public byte[] ThumbnailPhoto { get; set; }
        public List<Guid> OpuIds { get; set; }
        public bool IsSelfRegistration { get; set; }
    }
}
