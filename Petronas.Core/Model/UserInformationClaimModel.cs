using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Petronas.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Petronas.Core.Model
{
    public class UserInformationClaimModel
    {
        public UserInformationClaimModel()
        {
            this.ListUserRoles = new Collection<string>();
            this.ListUserRoleIds = new Collection<Guid>();
        }

        public Guid Id { get; set; }
        public string Domain { get; set; }
        public string UserName { get; set; }
        public bool IsRegistered { get; set; }

        private string _fullUserName;
        public string FullUserName
        {
            get
            {
                if (_fullUserName == null)
                {
                    _fullUserName = !string.IsNullOrEmpty(Domain) ? $"{Domain}\\{UserName}" : UserName;
                }

                return _fullUserName;
            }
        }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public IEnumerable<string> ListUserRoles { get; set; }
        public IEnumerable<Guid> ListUserRoleIds { get; set; }

        public Guid? CredentialSourceId { get; set; }

        public string Pin { get; set; }
        public Guid? LastLoginEnterpriseId { get; set; }

        [JsonConverter(typeof(ImageResolverConverter), typeof(CamelCasePropertyNamesContractResolver))]
        public byte[] ThumbnailPhoto
        {
            get; set;
        }

        public IEnumerable<OpuInfo> MdEnterprises { get; set; }
        [JsonIgnore]
        public IEnumerable<Guid> MdEnterpriseIds
        {
            get
            {
                if (MdEnterprises != null && MdEnterprises.Any())
                {
                    return MdEnterprises.Select(d => d.Id);
                }

                return new Collection<Guid>();
            }
        }


        private Guid? _OpuId;
        public Guid OpuId
        {
            get
            {
                if (_OpuId == null)
                {
                    if (MdEnterprises != null && MdEnterprises.Any())
                    {
                        _OpuId = MdEnterprises.Select(t => t.Id).FirstOrDefault();
                    }
                    if (_OpuId == null) _OpuId = Guid.Empty;
                }

                return _OpuId.Value;
            }
        }

        public string OpuName
        {
            get
            {
                if (MdEnterprises != null && MdEnterprises.Any())
                {
                    return MdEnterprises.Where(t => t.Id == OpuId).Select(t => t.Name).FirstOrDefault();
                }

                return null;
            }
        }

        public bool IsShowFiveStarFeedback { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
    }

    public class OpuInfo
    {
        public Guid Id { get; set; }
        [JsonIgnore]
        public string Name { get; set; }
    }

    public class EnterpriseNodeInfo
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string LevelName { get; set; }
    }
}