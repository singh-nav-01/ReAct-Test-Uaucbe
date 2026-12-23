using System;
using System.Collections.Generic;
using System.Security.Principal;

namespace Petronas.Core.Model
{
    public class ADUserInfo : IComparable, IEquatable<ADUserInfo>
    {
        /// <summary>
        /// Unique User Id
        /// </summary>
        public Guid Id { get; internal set; }

        /// <summary>
        /// Unique User SId
        /// </summary>
        public byte[] SId { get; internal set; }

        /// <summary>
        /// User account name
        /// </summary>
        public string Name { get; internal set; }

        /// <summary>
        /// User given name
        /// </summary>
        public string GivenName { get; internal set; }

        /// <summary>
        /// User surname
        /// </summary>
        public string Surname { get; internal set; }

        /// <summary>
        /// Distinguished Name
        /// </summary>
        public string DistinguishedName { get; internal set; }

        /// <summary>
        /// User email address
        /// </summary>
        public string Email { get; internal set; }

        /// <summary>
        /// User Telephone number
        /// </summary>
        public string PhoneNo { get; internal set; }

        /// <summary>
        /// Group or User
        /// </summary>
        public PrincipalType PrincipalType { get; internal set; }

        /// <summary>
        /// Group user belong to
        /// </summary>
        public IList<string> MemberOf { get; internal set; }

        private string _accountName;

        /// <summary>
        /// Department name of user
        /// </summary>
        public string Department { get; internal set; }

        /// <summary>
        /// Company name of user
        /// </summary>
        public string Company { get; internal set; }

        /// <summary>
        /// Office name of user
        /// </summary>
        public string Office { get; internal set; }

        /// <summary>
        /// Thumbnail photo of user
        /// </summary>
        public byte[] ThumbnailPhoto { get; internal set; }

        public string EmployeeNumber { get; set; }

        public string Division { get; set; }

        public string Title { get; set; }

        public string TelephoneNumber { get; set; }

        public string Mobile { get; set; }

        /// <summary>
        /// Get account domain nam
        /// </summary>
        public string AccountName
        {
            get
            {
                if (_accountName == null)
                {
                    if (SId != null)
                    {
                        try
                        {
                            var sid = new SecurityIdentifier(SId, 0);

                            _accountName = sid.Translate(typeof(NTAccount)).ToString();
                            if (_accountName.Contains("\\"))
                            {
                                _accountName = _accountName.Remove(0, _accountName.LastIndexOf("\\", StringComparison.Ordinal) + 1);
                            }
                        }
                        catch (IdentityNotMappedException)
                        {
                            _accountName = Name;
                        }
                    }
                }

                return _accountName;
            }

            internal set { _accountName = value; }
        }

        private string _sIdString;

        /// <summary>
        /// Get account domain nam
        /// </summary>
        public string SIdString
        {
            get
            {
                if (_sIdString == null)
                {
                    if (SId != null)
                    {
                        var sid = new SecurityIdentifier(SId, 0);

                        _sIdString = sid.ToString();
                    }
                }

                return _sIdString;
            }
        }

        /// <summary>
        /// get display name of UserInfo
        /// </summary>
        /// <returns>return display user name</returns>
        public override string ToString()
        {
            return GivenName;
        }

        public int CompareTo(object obj)
        {
            if (obj == null) return -1;

            if (!(obj is ADUserInfo))
                throw new ArgumentException("Object is not a User Info.");

            var p2 = (ADUserInfo)obj;

            return Id.CompareTo(p2.Id);
        }

        public bool Equals(ADUserInfo other)
        {
            return other != null && Id.Equals(other.Id);
        }
    }

    /// <summary>
    /// Type of Pricipal
    /// </summary>
    public enum PrincipalType
    {
        /// <summary>
        /// AD Group
        /// </summary>
        Group,

        /// <summary>
        /// AD User
        /// </summary>
        Person
    }

    public class UserInfo
    {
        public Guid Id { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string Domain { get; set; }
        public string AccountName { get; set; }
        public string Company { get; set; }
        public string Department { get; set; }
        public string Office { get; set; }
        public string Division { get; set; }
        public string EmployeeNumber { get; set; }
        public byte[] ThumbnailPhoto { get; set; }
        public string PreferredCompany { get; set; }
    }
}
