using Petronas.Core.Common;
using Petronas.Core.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using PrincipalType = Petronas.Core.Model.PrincipalType;
using UserInformation = Petronas.Core.Model.UserInfo;

namespace Petronas.Core.Helpers
{
    public class AdHelper
    {
        private readonly string _ldapPathPetronas = CommonHelper.GetAppSetting(Constant.Configuration.LdapPathPetronas);
        private readonly string _ldapPathKLCC = CommonHelper.GetAppSetting(Constant.Configuration.LdapPathKLCC);
        private readonly string _ldapUsername = CommonHelper.GetAppSetting(Constant.Configuration.LdapUsername);
        private readonly string _ldapPassword = CommonHelper.GetAppSetting(Constant.Configuration.LdapPassword);

        public IList<ADUserInfo> Search(string term, string domain)
        {
            return Search(term, 50, false, domain);
        }

        public IList<ADUserInfo> Search(string term, bool userOnly, string domain)
        {
            return Search(term, 50, userOnly, domain);
        }

        public IList<ADUserInfo> Search(string term, int limit, string domain)
        {
            return Search(term, limit, false, domain);
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public IList<ADUserInfo> Search(string term, int limit, bool userOnly, string domain)
        {
            if (string.IsNullOrEmpty(term)) return new List<ADUserInfo>();

            using (var entry = OpenEntry(domain))
            {

                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter = string.Format("(&(objectClass=User)(anr={0}*))", term);

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sn"); // Surname
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("department"); //department
                    mySearcher.PropertiesToLoad.Add("physicalDeliveryOfficeName"); // Location
                    mySearcher.PropertiesToLoad.Add("company");//company
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number
                    mySearcher.PropertiesToLoad.Add("thumbnailPhoto"); //photo
                    mySearcher.PropertiesToLoad.Add("employeeNumber"); //employeeNumber
                    mySearcher.PropertiesToLoad.Add("division"); //division
                    mySearcher.PropertiesToLoad.Add("mobile"); //mobileNumber
                    mySearcher.PropertiesToLoad.Add("title"); //employeePosition

                    mySearcher.PageSize = limit;

                    mySearcher.Sort = new SortOption("displayName", SortDirection.Ascending);

                    var result = mySearcher.FindAll();

                    return (from SearchResult r in result
                            where r.Properties.Contains("mail")
                            let email = Convert.ToString(r.Properties["mail"])
                            where !string.IsNullOrEmpty(email)
                            select ToUser(r)).ToList();
                }
            }
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public IList<ADUserInfo> SearchAuthor(string term, int limit, string domain)
        {
            using (var entry = OpenEntry(domain))
            {

                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter = string.Format("(&(objectClass=User)(anr={0}*))", term);

                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName    
                    mySearcher.SizeLimit = limit;

                    mySearcher.Sort = new SortOption("displayName", SortDirection.Ascending);

                    var result = mySearcher.FindAll();

                    return (from SearchResult r in result
                            where r.Properties.Contains("mail")
                            let email = Convert.ToString(r.Properties["mail"][0])
                            where !string.IsNullOrEmpty(email)
                            select ToAuthorUser(r)).ToList();
                }
            }
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public IList<ADUserInfo> SearchEmailToShare(string term, int limit, string domain)
        {
            using (var entry = OpenEntry(domain))
            {

                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter = string.Format("(&(objectClass=User)(anr={0}*))", term);

                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName  
                    mySearcher.PropertiesToLoad.Add("title"); //employeePosition
                    mySearcher.PropertiesToLoad.Add("physicalDeliveryOfficeName"); // Location
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.SizeLimit = limit;

                    mySearcher.Sort = new SortOption("sAMAccountName", SortDirection.Ascending);

                    var result = mySearcher.FindAll();

                    return (from SearchResult r in result
                            where r.Properties.Contains("mail")
                            let email = Convert.ToString(r.Properties["mail"][0])
                            where !string.IsNullOrEmpty(email)
                            select ToEmailShare(r)).ToList();
                }
            }
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public ADUserInfo SearchExactAd(string user, string domain, bool isIncludeDisabledUser = false)
        {
            if (string.IsNullOrEmpty(user)) return null;
            if (user.Contains("\\"))
            {
                user = user.Remove(0, user.LastIndexOf("\\", StringComparison.Ordinal) + 1);
            }

            using (var entry = OpenEntry(domain))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    var u = new ADUserInfo();
                    if (!CheckEmailFormat(user)) //Not email
                    {
                        mySearcher.Filter = string.Format("(&(sAMAccountName={0})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))", user);
                        if (isIncludeDisabledUser)
                        {
                            mySearcher.Filter = string.Format("(&(sAMAccountName={0})(|(objectCategory=User)(objectCategory=Group)))", user);
                        }
                        mySearcher.PropertiesToLoad.Add("givenName"); // Name
                        mySearcher.PropertiesToLoad.Add("sn"); // Surname
                        mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                        mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                        mySearcher.PropertiesToLoad.Add("mail"); // Email 
                        mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                        mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                        mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                        mySearcher.PropertiesToLoad.Add("memberOf");
                        mySearcher.PropertiesToLoad.Add("distinguishedName");
                        mySearcher.PropertiesToLoad.Add("department"); //department
                        mySearcher.PropertiesToLoad.Add("physicalDeliveryOfficeName"); // Location
                        mySearcher.PropertiesToLoad.Add("company");//company
                        mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number
                        mySearcher.PropertiesToLoad.Add("thumbnailPhoto"); //photo
                        mySearcher.PropertiesToLoad.Add("employeeNumber"); //employeeNumber
                        mySearcher.PropertiesToLoad.Add("division"); //division
                        mySearcher.PropertiesToLoad.Add("mobile"); //mobileNumber
                        mySearcher.PropertiesToLoad.Add("title"); //employeePosition

                        var r = mySearcher.FindOne();

                        u = ToUser(r);
                    }
                    else
                    {
                        mySearcher.Filter = string.Format("(&(mail={0})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))", user);
                        if (isIncludeDisabledUser)
                        {
                            mySearcher.Filter = string.Format("(&(mail={0})(|(objectCategory=User)(objectCategory=Group)))", user);
                        }
                        mySearcher.PropertiesToLoad.Add("givenName"); // Name
                        mySearcher.PropertiesToLoad.Add("sn"); // Surname
                        mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                        mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                        mySearcher.PropertiesToLoad.Add("mail"); // Email 
                        mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                        mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                        mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                        mySearcher.PropertiesToLoad.Add("memberOf");
                        mySearcher.PropertiesToLoad.Add("distinguishedName");
                        mySearcher.PropertiesToLoad.Add("department"); //department
                        mySearcher.PropertiesToLoad.Add("physicalDeliveryOfficeName"); // Location
                        mySearcher.PropertiesToLoad.Add("company");//company
                        mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number
                        mySearcher.PropertiesToLoad.Add("thumbnailPhoto"); //photo
                        mySearcher.PropertiesToLoad.Add("employeeNumber"); //employeeNumber
                        mySearcher.PropertiesToLoad.Add("division"); //division
                        mySearcher.PropertiesToLoad.Add("mobile"); //mobileNumber
                        mySearcher.PropertiesToLoad.Add("title"); //employeePosition

                        var r = mySearcher.FindOne();
                        if (r != null)
                        {
                            if (r.Properties.Contains("mail"))
                            {
                                var email = Convert.ToString(r.Properties["mail"][0]);
                                if (!string.IsNullOrEmpty(email))
                                {
                                    u = ToUser(r);
                                }
                            }
                            else
                            {
                                u = ToUser(r);
                            }
                        }

                    }

                    return u;
                }
            }
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public ADUserInfo GetByDistinguishedName(string distinguishedName, string domain)
        {
            using (var entry = OpenEntry(domain))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter = string.Format("(&(distinguishedName={0})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))", distinguishedName);

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sn"); // Surname
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("department"); //department
                    mySearcher.PropertiesToLoad.Add("physicalDeliveryOfficeName"); // Location
                    mySearcher.PropertiesToLoad.Add("company");//company
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number
                    mySearcher.PropertiesToLoad.Add("thumbnailPhoto"); //photo
                    mySearcher.PropertiesToLoad.Add("employeeNumber"); //employeeNumber
                    mySearcher.PropertiesToLoad.Add("division"); //division
                    mySearcher.PropertiesToLoad.Add("mobile"); //mobileNumber
                    mySearcher.PropertiesToLoad.Add("title"); //employeePosition

                    var r = mySearcher.FindOne();

                    var u = ToUser(r);

                    return u;
                }
            }
        }

        public ADUserInfo GetByAccountName(string accountName, string domain)
        {
            if (string.IsNullOrEmpty(accountName)) return null;

            var accounts = accountName.Split(new[] { "\\" }, StringSplitOptions.RemoveEmptyEntries);

            return SearchExactAd(accounts.Length > 1 ? accounts[1] : accounts[0], domain);
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public ADUserInfo GetBySId(string sid, string domain)
        {

            using (var entry = OpenEntry(domain))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter = string.Format("(&(objectSid={0})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))", sid);

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sn"); // Surname
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("department"); //department
                    mySearcher.PropertiesToLoad.Add("physicalDeliveryOfficeName"); // Location
                    mySearcher.PropertiesToLoad.Add("company");//company
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number
                    mySearcher.PropertiesToLoad.Add("thumbnailPhoto"); //photo
                    mySearcher.PropertiesToLoad.Add("employeeNumber"); //employeeNumber
                    mySearcher.PropertiesToLoad.Add("division"); //division
                    mySearcher.PropertiesToLoad.Add("mobile"); //mobileNumber
                    mySearcher.PropertiesToLoad.Add("title"); //employeePosition

                    var r = mySearcher.FindOne();

                    var u = ToUser(r);

                    return u;
                }
            }
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public ADUserInfo GetUserProfileById(Guid id, string domain)
        {
            var userObjectGuid = Convert.ToString(id);
            using (var entry = OpenEntry(domain))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter = string.Format("(&(objectGUID={0})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))", GetBinaryStringFromGuid(userObjectGuid));

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sn"); // Surname
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("department"); //department
                    mySearcher.PropertiesToLoad.Add("physicalDeliveryOfficeName"); // Location
                    mySearcher.PropertiesToLoad.Add("company");//company
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number
                    mySearcher.PropertiesToLoad.Add("thumbnailPhoto"); //photo
                    mySearcher.PropertiesToLoad.Add("employeeNumber"); //employeeNumber
                    mySearcher.PropertiesToLoad.Add("division"); //division
                    mySearcher.PropertiesToLoad.Add("mobile"); //mobileNumber
                    mySearcher.PropertiesToLoad.Add("title"); //employeePosition

                    var r = mySearcher.FindOne();

                    var u = ToUser(r);

                    return u;
                }
            }
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public IList<ADUserInfo> GetUserByGroup(string groupName, string domain)
        {
            if (string.IsNullOrEmpty(groupName)) return new List<ADUserInfo>();

            var principal = GetByAccountName(groupName, domain);

            if (principal == null || principal.PrincipalType == PrincipalType.Person)
            {
                return new List<ADUserInfo>();
            }

            using (var entry = OpenEntry(domain))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter = string.Format("(&(memberOf={0})(objectCategory=User))", principal.DistinguishedName);

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sn"); // Surname
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("department"); //department
                    mySearcher.PropertiesToLoad.Add("physicalDeliveryOfficeName"); // Location
                    mySearcher.PropertiesToLoad.Add("company");//company
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number
                    mySearcher.PropertiesToLoad.Add("thumbnailPhoto"); //photo
                    mySearcher.PropertiesToLoad.Add("employeeNumber"); //employeeNumber
                    mySearcher.PropertiesToLoad.Add("division"); //division
                    mySearcher.PropertiesToLoad.Add("mobile"); //mobileNumber
                    mySearcher.PropertiesToLoad.Add("title"); //employeePosition

                    mySearcher.Sort = new SortOption("sAMAccountName", SortDirection.Ascending);

                    var result = mySearcher.FindAll();

                    return (from SearchResult r in result select ToUser(r)).ToList();
                }
            }
        }

        public IList<ADUserInfo> Search(string company, string office, string department, string userName, int limit, string domain)
        {
            IList<ADUserInfo> usersResult;
            if (string.IsNullOrEmpty(userName))
            {
                usersResult = Search(company, office, department, limit, domain);
                return usersResult;
            }

            usersResult = Search(userName, limit, true, domain);

            if (usersResult.Count == 0)
                return null;
            if (string.IsNullOrEmpty(company))
            {
                IEnumerable<ADUserInfo> result = usersResult;

                if (!string.IsNullOrEmpty(department))
                {
                    result = string.IsNullOrEmpty(office) ? usersResult.Where(userInfo => userInfo.Department == department)
                        : usersResult.Where(userInfo => userInfo.Department == department && userInfo.Office == office);
                }

                return result.ToList();
            }
            if (string.IsNullOrEmpty(office))
            {
                var users = usersResult.Where(userInfo => userInfo.Company == company);
                return users.ToList();
            }
            if (string.IsNullOrEmpty(department))
            {
                var users =
                    usersResult.Where(userInfo => ((userInfo.Company == company) && (userInfo.Office == office)));
                return users.ToList();
            }
            else
            {
                var users =
                    usersResult.Where(userInfo => (userInfo.Company == company && userInfo.Office == office));
                return users.ToList();
            }
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public IList<ADUserInfo> Search(string company, string office, string department, int limit, string domain)
        {
            using (var entry = OpenEntry(domain))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sn"); // Surname
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("department"); //department
                    mySearcher.PropertiesToLoad.Add("physicalDeliveryOfficeName"); // Location
                    mySearcher.PropertiesToLoad.Add("company");//company
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number
                    mySearcher.PropertiesToLoad.Add("thumbnailPhoto"); //photo
                    mySearcher.PropertiesToLoad.Add("employeeNumber"); //employeeNumber
                    mySearcher.PropertiesToLoad.Add("division"); //division
                    mySearcher.PropertiesToLoad.Add("mobile"); //mobileNumber
                    mySearcher.PropertiesToLoad.Add("title"); //employeePosition

                    mySearcher.PageSize = limit;

                    mySearcher.Sort = new SortOption("sAMAccountName", SortDirection.Ascending);

                    var result = mySearcher.FindAll();

                    return (from SearchResult r in result
                            where r.Properties.Contains("mail")
                            let email = Convert.ToString(r.Properties["mail"][0])
                            where !string.IsNullOrEmpty(email)
                            select ToUser(r)).ToList();
                }
            }
        }

        #region Helper Methods
        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        [SuppressMessage("Microsoft.Reliability", "CA2000:DisposeObjectsBeforeLosingScope", Justification = "Returns disposable object for other methods.")]
        protected virtual DirectoryEntry OpenEntry(string domain)
        {
            var ldapPath = string.Empty;

            switch (domain)
            {
                case "KLCC":
                    ldapPath = _ldapPathKLCC;
                    break;
                default:
                    ldapPath = _ldapPathPetronas;
                    break;
            }


            var entry = new DirectoryEntry(ldapPath);
            var un = _ldapUsername;

            if (!string.IsNullOrEmpty(un))
            {
                entry.Username = un;
                entry.Password = _ldapPassword;
            }
            entry.AuthenticationType = AuthenticationTypes.SecureSocketsLayer;

            return entry;
        }

        private static string GetBinaryStringFromGuid(string guidstring)
        {
            Guid guid = new Guid(guidstring);

            byte[] bytes = guid.ToByteArray();

            StringBuilder sb = new StringBuilder();

            foreach (byte b in bytes)
            {
                sb.Append(string.Format(@"\{0}", b.ToString("X")));
            }

            return sb.ToString();
        }

        private bool CheckEmailFormat(string inputValue)
        {
            const string pattern = @"^(?!\.)(""([^""\r\\]|\\[""\r\\])*""|" + @"([-a-z0-9!#$%&'*+/=?^_`{|}~]|(?<!\.)\.)*)(?<!\.)" + @"@[a-z0-9][\w\.-]*[a-z0-9]\.[a-z][a-z\.]*[a-z]$";
            var regex = new Regex(pattern, RegexOptions.IgnoreCase);
            var match = regex.Match(inputValue);
            return match.Success;
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        private ADUserInfo ToUser(SearchResult r)
        {
            var user = new ADUserInfo();

            if (r.Properties["mail"].Count > 0)
            {
                user.Email = r.Properties["mail"][0].ToString();
            }

            if (r.Properties["telephoneNumber"].Count > 0)
            {
                var phoneNum = r.Properties["telephoneNumber"][0].ToString();
                phoneNum = phoneNum.Replace("_", "").Replace(" ", "");
                user.PhoneNo = phoneNum;
            }

            user.Id = new Guid((byte[])r.Properties["objectGUID"][0]);

            if (r.Properties["givenName"].Count > 0)
            {
                user.Name = r.Properties["givenName"][0].ToString().ToLower();
            }
            if (r.Properties["sAMAccountName"].Count > 0)
            {
                user.AccountName = r.Properties["sAMAccountName"][0].ToString().ToLower();
            }

            if (r.Properties["sn"].Count > 0)
            {
                user.Surname = r.Properties["sn"][0].ToString().ToLower();
            }

            if (r.Properties["displayName"].Count > 0)
            {
                user.GivenName = r.Properties["displayName"][0].ToString();
            }

            if (r.Properties["objectSid"].Count > 0)
            {
                user.SId = (byte[])r.Properties["objectSid"][0];
            }

            if (r.Properties["objectCategory"].Count > 0)
            {
                var text = r.Properties["objectCategory"][0].ToString();
                user.PrincipalType = text.Contains("Group") ? PrincipalType.Group : PrincipalType.Person;
            }

            if (r.Properties["distinguishedName"].Count > 0)
            {
                user.DistinguishedName = r.Properties["distinguishedName"][0].ToString();
            }

            if (r.Properties["department"].Count > 0)
            {
                user.Department = r.Properties["department"][0].ToString();
            }

            if (r.Properties["physicalDeliveryOfficeName"].Count > 0)
            {
                user.Office = r.Properties["physicalDeliveryOfficeName"][0].ToString();
            }

            if (r.Properties["company"].Count > 0)
            {
                user.Company = r.Properties["company"][0].ToString();
            }

            if (r.Properties["thumbnailPhoto"].Count > 0)
            {
                user.ThumbnailPhoto = r.Properties["thumbnailPhoto"][0] as byte[];
            }
            if (r.Properties["employeeNumber"].Count > 0)
            {
                user.EmployeeNumber = r.Properties["employeeNumber"][0].ToString();
            }
            if (r.Properties["division"].Count > 0)
            {
                user.Division = r.Properties["division"][0].ToString();
            }

            if (r.Properties["title"].Count > 0)
            {
                user.Title = r.Properties["title"][0].ToString();
            }
            if (r.Properties["mobile"].Count > 0)
            {
                var phoneNum = r.Properties["mobile"][0].ToString();
                phoneNum = phoneNum.Replace("_", "").Replace(" ", "");
                user.Mobile = phoneNum;
            }


            IList<string> groups = new List<string>();

            if (user.PrincipalType == PrincipalType.Person)
            {
                var groupCount = r.Properties["memberOf"].Count;

                for (var counter = 0; counter < groupCount; counter++)
                {
                    groups.Add((string)r.Properties["memberOf"][counter]);
                }

                user.MemberOf = groups;
            }

            return user;
        }
        #endregion

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        private ADUserInfo ToEmailShare(SearchResult r)
        {
            var user = new ADUserInfo();

            if (r.Properties["mail"].Count > 0)
            {
                user.Email = r.Properties["mail"][0].ToString();
            }

            if (r.Properties["sAMAccountName"].Count > 0)
            {
                user.AccountName = r.Properties["sAMAccountName"][0].ToString().ToLower();
            }

            if (r.Properties["physicalDeliveryOfficeName"].Count > 0)
            {
                user.Office = r.Properties["physicalDeliveryOfficeName"][0].ToString();
            }

            if (r.Properties["displayName"].Count > 0)
            {
                user.GivenName = r.Properties["displayName"][0].ToString();
            }

            if (r.Properties["title"].Count > 0)
            {
                user.Title = r.Properties["title"][0].ToString();
            }

            return user;
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        private ADUserInfo ToAuthorUser(SearchResult r)
        {
            var user = new ADUserInfo();

            if (r.Properties["sAMAccountName"].Count > 0)
            {
                user.AccountName = r.Properties["sAMAccountName"][0].ToString().ToLower();
            }

            if (r.Properties["displayName"].Count > 0)
            {
                user.GivenName = r.Properties["displayName"][0].ToString();
            }

            return user;
        }

        public UserInformation GetUserProfile(string username, string domain)
        {
            var adUserProfile = SearchExactAd(username, domain);

            if (adUserProfile == null)
                return null;

            var userProfile = new UserInformation
            {
                DisplayName = adUserProfile.Name,
                Id = adUserProfile.Id,
                Email = adUserProfile.Email,
                Domain = domain
            };

            return userProfile;
        }

        #region ORGA
        private string[] _petAdProperties;
        private string[] PetAdProperties
        {
            get
            {
                if (_petAdProperties == null)
                {
                    _petAdProperties = new string[]
                    {
                        AdProperty.Name,
                        AdProperty.Mail,
                        AdProperty.FirstName,
                        AdProperty.LastName,
                        AdProperty.DisplayName,

                        AdProperty.StaffId,
                        AdProperty.ObjectGuid,
                        AdProperty.ObjectSid,
                        AdProperty.ObjectCategory,
                        AdProperty.MemberOf,
                        AdProperty.DistinguishedName,
                        AdProperty.Department,
                        AdProperty.PhysicalDeliveryOfficeName,
                        AdProperty.Company,
                        AdProperty.TelephoneNumber,
                        AdProperty.Division,
                        AdProperty.Mobile,
                        AdProperty.Position,
                        AdProperty.Manager
                    };
                }

                return _petAdProperties;
            }
        }
        public OrgaUserInformationViewModel SearchExactAdORGA(string user, string domain, bool includeThumbnailPhoto = false, bool includeSuperior = false)
        {
            if (string.IsNullOrEmpty(user)) return null;
            if (user.Contains("\\"))
            {
                user = user.Remove(0, user.LastIndexOf("\\", StringComparison.Ordinal) + 1);
            }

            using (var entry = OpenEntry(domain))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    var u = new OrgaUserInformationViewModel();
                    mySearcher.Filter = string.Format(!CheckEmailFormat(user)
                            ? "(&(sAMAccountName={0})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))"
                            : "(&(mail={0})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                        user);

                    mySearcher.PropertiesToLoad.AddRange(this.PetAdProperties);
                    if (includeThumbnailPhoto)
                    {
                        mySearcher.PropertiesToLoad.Add(AdProperty.ThumbnailPhoto);
                    }
                    if (includeSuperior)
                    {
                        mySearcher.PropertiesToLoad.Add(AdProperty.Manager);
                    }

                    var r = mySearcher.FindOne();

                    if (r == null) return u;

                    if (r.Properties.Contains(AdProperty.Mail))
                    {
                        var email = Convert.ToString(r.Properties[AdProperty.Mail][0]);
                        if (!string.IsNullOrEmpty(email))
                        {
                            u = ToUser(r, domain);
                        }
                    }
                    else
                    {
                        u = ToUser(r, domain);
                    }

                    return u;
                }
            }
        }
        private OrgaUserInformationViewModel ToUser(SearchResult r, string domain)
        {
            var user = new OrgaUserInformationViewModel();

            if (r.Properties[AdProperty.Name] != null && r.Properties[AdProperty.Name].Count > 0)
            {
                user.UserName = r.Properties[AdProperty.Name][0].ToString();
            }

            if (r.Properties[AdProperty.Mail] != null && r.Properties[AdProperty.Mail].Count > 0)
            {
                user.Email = r.Properties[AdProperty.Mail][0].ToString();
            }

            if (r.Properties[AdProperty.FirstName] != null && r.Properties[AdProperty.FirstName].Count > 0)
            {
                user.FirstName = r.Properties[AdProperty.FirstName][0].ToString();
            }

            if (r.Properties[AdProperty.LastName] != null && r.Properties[AdProperty.LastName].Count > 0)
            {
                user.LastName = r.Properties[AdProperty.LastName][0].ToString();
            }

            if (r.Properties[AdProperty.DisplayName] != null && r.Properties[AdProperty.DisplayName].Count > 0)
            {
                user.DisplayName = r.Properties[AdProperty.DisplayName][0].ToString();
            }

            if (r.Properties[AdProperty.StaffId] != null && r.Properties[AdProperty.StaffId].Count > 0)
            {
                user.StaffId = r.Properties[AdProperty.StaffId][0].ToString();
            }

            if (r.Properties[AdProperty.Department] != null && r.Properties[AdProperty.Department].Count > 0)
            {
                user.DepartmentName = r.Properties[AdProperty.Department][0].ToString();
            }

            if (r.Properties[AdProperty.Division] != null && r.Properties[AdProperty.Division].Count > 0)
            {
                user.AssetDivision = r.Properties[AdProperty.Division][0].ToString();
            }

            if (r.Properties[AdProperty.Company] != null && r.Properties[AdProperty.Company].Count > 0)
            {
                user.OpuName = r.Properties[AdProperty.Company][0].ToString();
            }

            if (r.Properties[AdProperty.TelephoneNumber] != null && r.Properties[AdProperty.TelephoneNumber].Count > 0)
            {
                user.ContactNumber = r.Properties[AdProperty.TelephoneNumber][0].ToString();
            }

            if (r.Properties[AdProperty.Mobile] != null && r.Properties[AdProperty.Mobile].Count > 0)
            {
                user.MobilePhone = r.Properties[AdProperty.Mobile][0].ToString();
            }

            if (r.Properties[AdProperty.Position] != null && r.Properties[AdProperty.Position].Count > 0)
            {
                user.Position = r.Properties[AdProperty.Position][0].ToString();
            }

            if (r.Properties[AdProperty.Manager] != null && r.Properties[AdProperty.Manager].Count > 0)
            {
                var manager = r.Properties[AdProperty.Manager][0].ToString();
                var managerInfo = GetByDistinguishedNameORGA(manager, domain);
                if (managerInfo != null && !string.IsNullOrEmpty(managerInfo.UserName))
                {
                    user.DirectSuperiorUserName = managerInfo.UserName;
                }
            }

            if (r.Properties[AdProperty.ThumbnailPhoto] != null && r.Properties[AdProperty.ThumbnailPhoto].Count > 0)
            {
                user.ThumbnailPhoto = (byte[])r.Properties[AdProperty.ThumbnailPhoto][0];
            }

            return user;
        }
        private OrgaUserInformationViewModel GetByDistinguishedNameORGA(string distinguishedName, string domain)
        {
            using (var entry = OpenEntry(domain))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter = string.Format("(&(distinguishedName={0})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))", distinguishedName);

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sn"); // Surname
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("department"); //department
                    mySearcher.PropertiesToLoad.Add("physicalDeliveryOfficeName"); // Location
                    mySearcher.PropertiesToLoad.Add("company");//company
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number
                    mySearcher.PropertiesToLoad.Add("thumbnailPhoto"); //photo
                    mySearcher.PropertiesToLoad.Add("employeeNumber"); //employeeNumber
                    mySearcher.PropertiesToLoad.Add("division"); //division
                    mySearcher.PropertiesToLoad.Add("mobile"); //mobileNumber
                    mySearcher.PropertiesToLoad.Add("title"); //employeePosition

                    var r = mySearcher.FindOne();

                    var u = ToUser(r, domain);

                    return u;
                }
            }
        }
        #endregion
    }
}
