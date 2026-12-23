using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Serilog;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.DirectoryServices;
using System.Linq;
using System.Text.RegularExpressions;

namespace Petronas.Data.Managers
{
    public class DirectoryManager : IDirectoryManager
    {
        private readonly string _dirConnection;
        private readonly string _dirUsername;
        private readonly string _dirPassword;

        public string AdConnectionString => _dirConnection;

        public string AdUsername => _dirUsername;

        public string AdPassword => _dirPassword;

        public DirectoryManager()
        {
            this._dirConnection = CommonHelper.GetAppSetting("petronas.directory.connection");
            if (this._dirConnection == null) { throw new ApplicationException("petronas.directory.connection is not configured in config file"); }

            this._dirUsername = CommonHelper.GetAppSetting("petronas.directory.username");
            if (string.IsNullOrEmpty(this._dirUsername)) { Log.Warning("petronas.directory.username is not configured in config file"); }

            this._dirPassword = CommonHelper.GetAppSetting("petronas.directory.password");
            if (string.IsNullOrEmpty(this._dirPassword)) { Log.Warning("petronas.directory.password is not configured in config file"); }
        }


        public UserInfo GetUserInformation(string username)
        {
            using (var entry = OpenEntry(_dirConnection))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter =
                        $"(&(sAMAccountName={username})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))";

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number
                    mySearcher.PropertiesToLoad.Add("thumbnailPhoto");
                    mySearcher.PropertiesToLoad.Add("employeeNumber");

                    mySearcher.PropertiesToLoad.Add("givenName"); // first name
                    mySearcher.PropertiesToLoad.Add("middleName");
                    mySearcher.PropertiesToLoad.Add("sn"); // last name
                    mySearcher.PropertiesToLoad.Add("title");
                    mySearcher.PropertiesToLoad.Add("company");
                    mySearcher.PropertiesToLoad.Add("department");

                    var r = mySearcher.FindOne();

                    var u = ToUser(r);

                    return u;
                }
            }
        }

        public UserInfo GetValidUser(string username)
        {
            using (var entry = OpenEntry(_dirConnection))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter =
                        string.Format(
                            "(&(sAMAccountName={0})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                            username);

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number
                    mySearcher.PropertiesToLoad.Add("thumbnailPhoto");
                    mySearcher.PropertiesToLoad.Add("employeeNumber");

                    var r = mySearcher.FindOne();

                    var u = ToUser(r);

                    return u;
                }
            }
        }

        public UserInfo GetValidUser(string username, string password)
        {
            using (var entry = OpenEntry(_dirConnection, username, password))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter =
                        $"(&(sAMAccountName={username})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))";

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number

                    var r = mySearcher.FindOne();

                    var u = ToUser(r);

                    return u;
                }
            }
        }

        public IList<UserInfo> Search(string term)
        {
            return Search(term, 50, false);
        }

        public IList<UserInfo> Search(string term, bool userOnly)
        {
            return Search(term, 50, userOnly);
        }

        public IList<UserInfo> Search(string term, int limit)
        {
            return Search(term, limit, false);
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public IList<UserInfo> Search(string term, int limit, bool userOnly)
        {
            if (string.IsNullOrEmpty(term)) return new List<UserInfo>();

            using (var entry = OpenEntry())
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {

                    const string pattern = "['\"]";
                    var isExactly = true;
                    var resultTermCheck = Regex.Replace(term, pattern, ";##");
                    var resultTerm = Regex.Replace(term, pattern, string.Empty);
                    var isEmail = Util.IsValidEmail(resultTerm);


                    if (!string.IsNullOrEmpty(resultTermCheck))
                    {
                        isExactly = resultTermCheck.Contains(";##");
                    }

                    if (isExactly)
                    {
                        if (!isEmail)
                        {
                            mySearcher.Filter =
                                string.Format(
                                    userOnly
                                        ? "(&(|(sAMAccountName={0})(displayName={0})(objectCategory=User))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))"
                                        : "(&(|(sAMAccountName={0})(displayName={0}))(|(objectCategory=User))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                                    resultTerm);
                        }
                        else
                        {
                            mySearcher.Filter =
                                $"(&(mail={resultTerm})(|(objectCategory=User))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))";
                        }
                    }
                    else
                    {
                        if (!isEmail)
                        {
                            mySearcher.Filter =
                                string.Format(
                                    userOnly
                                        ? "(&(|(sAMAccountName=*{0}*)(displayName=*{0}*))(objectCategory=User)(!(userAccountControl:1.2.840.113556.1.4.803:=2)))"
                                        : "(&(|(sAMAccountName=*{0}*)(displayName=*{0}*))(|(objectCategory=User))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                                    term);
                        }
                        else
                        {
                            mySearcher.Filter =
                                $"(&(mail={term})(|(objectCategory=User))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))";
                        }
                    }

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("department");
                    mySearcher.PropertiesToLoad.Add("physicalDeliveryOfficeName");
                    mySearcher.PropertiesToLoad.Add("company");
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number

                    mySearcher.PageSize = limit;

                    mySearcher.Sort = new SortOption("displayName", SortDirection.Ascending);

                    var result = mySearcher.FindAll();

                    return (from SearchResult r in result
                            where
                                r.Properties.Contains("mail")
                            let email = Convert.ToString(r.Properties["mail"][0])
                            where
                                !string.IsNullOrEmpty(email)
                            select ToUser(r)).ToList();
                }
            }
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public UserInfo SearchExact(string user)
        {
            if (string.IsNullOrEmpty(user)) return null;
            if (user.Contains("\\"))
            {
                user = user.Remove(0, user.LastIndexOf("\\", StringComparison.Ordinal) + 1);
            }

            using (var entry = OpenEntry())
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number
                    mySearcher.PropertiesToLoad.Add("thumbnailPhoto"); //thumbnailPhoto
                    mySearcher.PropertiesToLoad.Add("employeeNumber");
                    mySearcher.PropertiesToLoad.Add("middleName");
                    mySearcher.PropertiesToLoad.Add("sn"); // last name
                    mySearcher.PropertiesToLoad.Add("title");
                    mySearcher.PropertiesToLoad.Add("company");
                    mySearcher.PropertiesToLoad.Add("department");

                    if (Util.IsValidEmail(user))
                    {
                        mySearcher.Filter =
                            $"(&(mail={user})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))";
                    }
                    else
                    {
                        mySearcher.Filter =
                            $"(&(sAMAccountName={user})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))";
                    }

                    var r = mySearcher.FindOne();

                    return ToUser(r);
                }
            }
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public UserInfo GetByDistinguishedName(string distinguishedName)
        {
            using (var entry = OpenEntry())
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter =
                        $"(&(distinguishedName={distinguishedName})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))";

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number

                    var r = mySearcher.FindOne();

                    var u = ToUser(r);

                    return u;
                }
            }
        }

        public UserInfo GetByAccountName(string accountName)
        {
            if (string.IsNullOrEmpty(accountName)) return null;

            var accounts = accountName.Split(new[] { "\\" }, StringSplitOptions.RemoveEmptyEntries);

            return SearchExact(accounts.Length > 1 ? accounts[1] : accounts[0]);
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public UserInfo GetBySId(string sid)
        {

            using (var entry = OpenEntry())
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter =
                        $"(&(objectSid={sid})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))";

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("department");
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number

                    var r = mySearcher.FindOne();

                    var u = ToUser(r);

                    return u;
                }
            }
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public IList<UserInfo> GetUserByGroup(string groupName)
        {
            if (string.IsNullOrEmpty(groupName)) return new List<UserInfo>();

            var principal = GetByAccountName(groupName);

            if (principal == null || principal.PrincipalType == PrincipalType.Person)
            {
                return new List<UserInfo>();
            }

            using (var entry = OpenEntry())
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter = $"(&(memberOf={principal.DistinguishedName})(objectCategory=User))";

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number

                    mySearcher.Sort = new SortOption("sAMAccountName", SortDirection.Ascending);

                    var result = mySearcher.FindAll();

                    return (from SearchResult r in result select ToUser(r)).ToList();
                }
            }
        }

        public IList<UserInfo> Search(string company, string office, string department, string userName, int limit)
        {
            try
            {
                IList<UserInfo> usersResult;
                if (string.IsNullOrEmpty(userName))
                {
                    usersResult = Search(company, office, department, limit);
                    return usersResult;
                }

                usersResult = Search(userName, limit, true);
                if (usersResult.Count > 0)
                {
                    if (string.IsNullOrEmpty(company))
                    {
                        IEnumerable<UserInfo> result = usersResult;

                        if (!string.IsNullOrEmpty(department))
                        {
                            result = string.IsNullOrEmpty(office)
                                ? usersResult.Where(userInfo => userInfo.Department == department)
                                : usersResult.Where(
                                    userInfo => userInfo.Department == department && userInfo.Office == office);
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
            }
            catch (Exception)
            {
                return null;
            }

            return null;
        }

        /// <summary>
        /// Buil Filter condition for get user from AD
        /// </summary>
        /// <param name="company">company name</param>
        /// <param name="office">office name</param>
        /// <param name="department">department name</param>
        /// <returns>filter string</returns>
        public string FilterCondition(string company, string office, string department)
        {
            string filterResult;
            if (string.IsNullOrEmpty(company))
            {
                if (!string.IsNullOrEmpty(department))
                {
                    filterResult = string.IsNullOrEmpty(office)
                        ? string.Format(
                            "(&(department={0})(objectCategory=User)(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                            department)
                        : string.Format(
                            "(&(physicalDeliveryOfficeName={0})(department={1})(objectCategory=User)(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                            office, department);
                }
                else
                {
                    filterResult = string.IsNullOrEmpty(office)
                        ? "(&(objectCategory=User)(!(userAccountControl:1.2.840.113556.1.4.803:=2)))"
                        : string.Format(
                            "(&(physicalDeliveryOfficeName={0})(objectCategory=User)(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                            office);
                }
            }
            else
            {
                if (string.IsNullOrEmpty(office))
                {
                    filterResult = string.IsNullOrEmpty(department)
                        ? string.Format(
                            "(&(company={0})(objectCategory=User)(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                            company)
                        : string.Format(
                            "(&(company={0})(department={1})(objectCategory=User)(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                            company, department);
                }
                else
                {
                    filterResult = string.IsNullOrEmpty(department)
                        ? string.Format(
                            "(&(company={0})(physicalDeliveryOfficeName={1})(objectCategory=User)(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                            company, office)
                        : string.Format(
                            "(&(company={0})(physicalDeliveryOfficeName={1})(department={2})(objectCategory=User)(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                            company, office, department);
                }
            }
            return filterResult;
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public IList<UserInfo> Search(string company, string office, string department, int limit)
        {
            using (var entry = OpenEntry())
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {

                    mySearcher.Filter = FilterCondition(company, office, department);
                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("company"); // Group or User
                    mySearcher.PropertiesToLoad.Add("physicalDeliveryOfficeName");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number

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

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        private static UserInfo ToUser(SearchResult r)
        {
            if (r == null)
            {
                return null;
            }

            var user = new UserInfo();

            if (r.Properties["mail"].Count > 0)
            {
                user.Email = r.Properties["mail"][0].ToString();
            }

            if (r.Properties["telephoneNumber"].Count > 0)
            {
                var phoneNum = r.Properties["telephoneNumber"][0].ToString();
                phoneNum = phoneNum.Replace("+", "").Replace("-", "").Replace("_", "").Replace(" ", "");
                user.PhoneNo = phoneNum;
            }

            user.Id = new Guid((byte[])r.Properties["objectGUID"][0]);

            if (r.Properties["sAMAccountName"].Count > 0)
            {
                user.Name = r.Properties["sAMAccountName"][0].ToString().ToLower();
            }
            else if (r.Properties["givenName"].Count > 0)
            {
                user.Name = r.Properties["givenName"][0].ToString().ToLower();
            }

            if (r.Properties["displayName"].Count > 0)
            {
                user.DisplayName = r.Properties["displayName"][0].ToString();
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
                var photo = r.Properties["thumbnailPhoto"][0] as byte[];
                if (photo != null)
                {
                    user.ThumbnailPhoto = string.Format("data:image/gif;base64,{0}", Convert.ToBase64String(photo));
                }
            }

            if (r.Properties["employeeNumber"].Count > 0)
            {
                user.EmployeeNumber = r.Properties["employeeNumber"][0].ToString();
            }

            if (r.Properties["givenName"].Count > 0)
            {
                user.FirstName = r.Properties["givenName"][0].ToString();
            }
            if (r.Properties["middleName"].Count > 0)
            {
                user.MiddleName = r.Properties["middleName"][0].ToString();
            }
            if (r.Properties["sn"].Count > 0)
            {
                user.LastName = r.Properties["sn"][0].ToString();
            }
            if (r.Properties["title"].Count > 0)
            {
                user.Title = r.Properties["title"][0].ToString();
            }
            if (r.Properties["company"].Count > 0)
            {
                user.Company = r.Properties["company"][0].ToString();
            }
            if (r.Properties["department"].Count > 0)
            {
                user.Department = r.Properties["department"][0].ToString();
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

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        [SuppressMessage("Microsoft.Reliability", "CA2000:DisposeObjectsBeforeLosingScope",
            Justification = "Returns disposable object for other methods.")]
        protected virtual DirectoryEntry OpenEntry()
        {
            var entry = new DirectoryEntry(_dirConnection);

            if (!string.IsNullOrEmpty(_dirUsername))
            {
                entry.Username = _dirUsername;
                entry.Password = _dirPassword;
            }
            entry.AuthenticationType = AuthenticationTypes.SecureSocketsLayer;
            return entry;
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        [SuppressMessage("Microsoft.Reliability", "CA2000:DisposeObjectsBeforeLosingScope",
            Justification = "Returns disposable object for other methods.")]
        protected virtual DirectoryEntry OpenEntry(string domainConnection, string username, string password)
        {
            DirectoryEntry domainEntry = new DirectoryEntry
            {
                Path = domainConnection,
                //AuthenticationType = AuthenticationTypes.Secure,
                Username = username,
                Password = password
            };
            domainEntry.AuthenticationType = AuthenticationTypes.SecureSocketsLayer;
            return domainEntry;
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        [SuppressMessage("Microsoft.Reliability", "CA2000:DisposeObjectsBeforeLosingScope",
            Justification = "Returns disposable object for other methods.")]
        protected virtual DirectoryEntry OpenEntry(string domainConnection)
        {
            if (string.IsNullOrEmpty(domainConnection))
            {
                domainConnection = _dirConnection;
            }
            DirectoryEntry domainEntry = new DirectoryEntry
            {
                Path = domainConnection
                // AuthenticationType = AuthenticationTypes.Secure
            };

            domainEntry.AuthenticationType = AuthenticationTypes.SecureSocketsLayer;

            if (!string.IsNullOrEmpty(_dirUsername))
            {
                domainEntry.Username = _dirUsername;
                domainEntry.Password = _dirPassword;
            }
            return domainEntry;
        }

        public bool CheckConnection(string accountName)
        {
            try
            {
                var userCheckAdConnection = GetByAccountName(accountName);
                return userCheckAdConnection != null;
            }
            catch
            {
                return false;
            }
        }

        public UserInfo GetUserPhotoByUsername(string username)
        {
            using (var entry = OpenEntry(null))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter =
                        $"(&(sAMAccountName={username})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))";


                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID

                    mySearcher.PropertiesToLoad.Add("thumbnailPhoto");

                    var r = mySearcher.FindOne();

                    var u = ToUser(r);

                    return u;
                }
            }
        }
    }
}
