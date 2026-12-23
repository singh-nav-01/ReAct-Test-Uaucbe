using Newtonsoft.Json;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.DirectoryServices;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Petronas.Domain.Helpers
{
    public class ADHelper1
    {
        public UserInformationViewModel GetUserInformation(string domainConnection, string username, string userName, string password)
        {
            using (var entry = OpenEntry(domainConnection, userName, password))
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

                    mySearcher.PropertiesToLoad.Add("givenName"); // first name
                    mySearcher.PropertiesToLoad.Add("middleName");
                    mySearcher.PropertiesToLoad.Add("sn"); // last name
                    mySearcher.PropertiesToLoad.Add("title");
                    mySearcher.PropertiesToLoad.Add("company");
                    mySearcher.PropertiesToLoad.Add("department");

                    var r = mySearcher.FindOne();

                    var u = r == null ? null : ToUser(r);

                    return u;
                }
            }
        }

        public UserInformationViewModel GetValidUser(string domainConnection, string username, string userName, string password)
        {
            using (var entry = OpenEntry(domainConnection, userName, password))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter =
                        string.Format(
                            "(&(sAMAccountName={0})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                            username);

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sn"); // last name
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

                    var u = r == null ? null : ToUser(r);

                    return u;
                }
            }
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public PaginatedResult<UserInformationViewModel> Search(string term, int limit, bool userOnly, string connectionString, string userName, string password, SearchCommand searchCommand)
        {
            if (string.IsNullOrEmpty(term)) return new PaginatedResult<UserInformationViewModel>(
                     searchCommand.PageNumber,
                     searchCommand.PageSize,
                     0,
                     new List<UserInformationViewModel>());

            using (var entry = OpenEntry(connectionString, userName, password))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    const string pattern = "['\"]";
                    var isExactly = true;
                    var resultTermCheck = Regex.Replace(term, pattern, ";##");
                    var resultTerm = Regex.Replace(term, pattern, string.Empty);
                    var isEmail = CheckEmailFormat(resultTerm);


                    if (!string.IsNullOrEmpty(resultTermCheck))
                    {
                        isExactly = resultTermCheck.Contains(";##");
                    }

                    if (isExactly)
                    {
                        //(sAMAccountName={0})(displayName={0})(anr={0})(objectCategory=User)
                        //(sAMAccountName=*{0}*)(displayName=*{0}*)(anr=*{0}*)
                        if (!isEmail)
                        {
                            mySearcher.Filter =
                                string.Format(
                                    userOnly
                                        ? "(&(|(anr={0})(objectCategory=User))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))"
                                        : "(&(|(anr={0}))(|(objectCategory=User))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                                    resultTerm);
                        }
                        else
                        {
                            mySearcher.Filter =
                                string.Format(
                                    "(&(mail={0})(|(objectCategory=User))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                                    resultTerm);
                        }
                    }
                    else
                    {
                        if (!isEmail)
                        {
                            mySearcher.Filter =
                                string.Format(
                                    userOnly
                                        ? "(&(|(sAMAccountName={0}*)(displayName={0}*)(givenName={0}*)(sn={0}*)(mail={0}*))(objectCategory=User)(!(userAccountControl:1.2.840.113556.1.4.803:=2)))"
                                        : "(&(|(sAMAccountName={0}*)(displayName={0}*)(givenName={0}*)(sn={0}*)(mail={0}*))(|(objectCategory=User))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                                    term);
                        }
                        else
                        {
                            mySearcher.Filter =
                                string.Format(
                                    "(&(mail=*{0}*)(|(objectCategory=User))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                                    term);
                        }
                    }

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sn"); // last name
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
                    mySearcher.PropertiesToLoad.Add("thumbnailPhoto");

                    mySearcher.PageSize = limit;

                    mySearcher.Sort = new SortOption("displayName", SortDirection.Ascending);

                    var result = mySearcher.FindAll();
                    //Error: some user dont have email
                    //int total = result.Count;
                    //var finalResult = (from SearchResult r in result
                    //                   where r.Properties.Contains("mail")
                    //                   let email = Convert.ToString(r.Properties["mail"][0])
                    //                   where !string.IsNullOrEmpty(email)
                    //                   select ToUser(r))
                    //        .Skip(searchCommand.PageNumber * searchCommand.PageSize)
                    //        .Take(searchCommand.PageSize).ToList();


                    var resultFilter = (from SearchResult r in result
                                        where r.Properties.Contains("mail")
                                        let email = Convert.ToString(r.Properties["mail"][0])
                                        where !string.IsNullOrEmpty(email)
                                        select ToUser(r));
                    int total = resultFilter.Count();

                    var finalResult = resultFilter.Skip(searchCommand.PageNumber * searchCommand.PageSize)
                                                 .Take(searchCommand.PageSize).ToList();

                    return new PaginatedResult<UserInformationViewModel>(
                     searchCommand.PageNumber,
                     searchCommand.PageSize,
                     total,
                     finalResult);
                }
            }
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public UserInformationViewModel SearchExactAd(string user, string connectionString, string domainUserName, string domainPassword, bool includeThumbnailPhoto = false)
        {
            if (string.IsNullOrEmpty(user)) return null;
            if (user.Contains("\\"))
            {
                user = user.Remove(0, user.LastIndexOf("\\", StringComparison.Ordinal) + 1);
            }

            using (var entry = OpenEntry(connectionString, domainUserName, domainPassword))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    var u = new UserInformationViewModel();
                    if (!CheckEmailFormat(user)) //Not email
                    {
                        mySearcher.Filter =
                            string.Format(
                                "(&(sAMAccountName={0})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                                user);

                        mySearcher.PropertiesToLoad.Add("givenName"); // Name
                        mySearcher.PropertiesToLoad.Add("sn"); // last name
                        mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                        mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                        mySearcher.PropertiesToLoad.Add("mail"); // Email 
                        mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                        mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                        mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                        mySearcher.PropertiesToLoad.Add("memberOf");
                        mySearcher.PropertiesToLoad.Add("distinguishedName");
                        mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number
                        if (includeThumbnailPhoto)
                            mySearcher.PropertiesToLoad.Add("thumbnailPhoto");

                        var r = mySearcher.FindOne();

                        u = r == null ? null : ToUser(r);
                    }
                    else
                    {
                        mySearcher.Filter =
                            string.Format(
                                "(&(mail={0})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                                user);

                        mySearcher.PropertiesToLoad.Add("givenName"); // Name
                        mySearcher.PropertiesToLoad.Add("sn"); // last name
                        mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                        mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                        mySearcher.PropertiesToLoad.Add("mail"); // Email 
                        mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                        mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                        mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                        mySearcher.PropertiesToLoad.Add("memberOf");
                        mySearcher.PropertiesToLoad.Add("distinguishedName");
                        mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number
                        if (includeThumbnailPhoto)
                            mySearcher.PropertiesToLoad.Add("thumbnailPhoto");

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

        /// <summary>
        /// Search ad users by using usernames.
        /// </summary>
        /// <param name="usernames"></param>
        /// <param name="connectionString"></param>
        /// <param name="domainUserName"></param>
        /// <param name="domainPassword"></param>
        /// <param name="includeThumbnailPhoto"></param>
        /// <returns></returns>
        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        public List<UserInformationViewModel> SearchAdUsers(List<string> usernames, List<string> emails, string connectionString, string domainUserName, string domainPassword, bool includeThumbnailPhoto = false)
        {
            var filterUserCommand = new StringBuilder();

            // Search by usernames
            if (usernames != null || usernames?.Count > 0)
            {
                for (var index = 0; index < usernames.Count; index++)
                {
                    var username = usernames[index];

                    if (username.Contains("\\"))
                        usernames[index] = username.Remove(0, username.LastIndexOf("\\", StringComparison.Ordinal) + 1);

                    filterUserCommand.Append($"(sAMAccountName={username})");

                }
            }

            // Search by emails
            if (emails != null || emails?.Count > 0)
            {
                foreach (var email in emails)
                {
                    filterUserCommand.Append($"(mail={email})");
                }
            }

            using (var entry = OpenEntry(connectionString, domainUserName, domainPassword))
            {
                using (var mySearcher = new DirectorySearcher(entry))
                {
                    mySearcher.Filter =
                        $"(&(|{filterUserCommand})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))";

                    var users = new List<UserInformationViewModel>();

                    mySearcher.PropertiesToLoad.Add("givenName"); // Name
                    mySearcher.PropertiesToLoad.Add("sn"); // last name
                    mySearcher.PropertiesToLoad.Add("sAMAccountName"); // Name
                    mySearcher.PropertiesToLoad.Add("displayName"); // DisplayName                
                    mySearcher.PropertiesToLoad.Add("mail"); // Email 
                    mySearcher.PropertiesToLoad.Add("objectGUID"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectSid"); // GUID
                    mySearcher.PropertiesToLoad.Add("objectCategory"); // Group or User
                    mySearcher.PropertiesToLoad.Add("memberOf");
                    mySearcher.PropertiesToLoad.Add("distinguishedName");
                    mySearcher.PropertiesToLoad.Add("telephoneNumber"); //telephone number

                    if (includeThumbnailPhoto)
                        mySearcher.PropertiesToLoad.Add("thumbnailPhoto");

                    var adUsers = mySearcher.FindAll();

                    if (adUsers.Count < 1)
                        return new List<UserInformationViewModel>();


                    for (var adUserIndex = 0; adUserIndex < adUsers.Count; adUserIndex++)
                    {
                        var adUser = adUsers[adUserIndex];
                        users.Add(ToUser(adUser));
                    }

                    return users;
                }
            }
        }

        public List<UserInformationViewModel> SearchAdUsersByCredentialSource(Dictionary<string, List<string>> emailsByCredentialSource
                                                                        , Dictionary<string, CredentialSource> credentialSourceNameToCredentialSource)
        {
            var users = new List<UserInformationViewModel>();

            foreach (KeyValuePair<string, List<string>> email in emailsByCredentialSource)
            {
                if (email.Value.Any())
                {
                    var credentialSource = credentialSourceNameToCredentialSource[email.Key];
                    var result = SearchUserFromHsseMarsForUpload(email.Value, credentialSource.ConnectionString, credentialSource.UserName, credentialSource.Password);
                    users.AddRange(result.Result);
                }
            }

            return users;
        }


        private async Task<List<UserInformationViewModel>> SearchUserFromHsseMarsForUpload(List<string> emails, string connectionString, string domainUserName, string domainPassword)
        {

            var paramGetUserAdModel = new ParamGetUserAdModel
            {
                Emails = emails,
                ConnectionString = connectionString,
                DomainUserName = domainUserName,
                DomainPassword = domainPassword
            };


            var url = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                          .MarsGetUserADFromUAUCUrl) + "SearchUserAdForUploadUserFromUAUC";

            var parameters = JsonConvert.SerializeObject(paramGetUserAdModel);
            var response = ApiHelper.Post(url, parameters);

            if (!response.IsSuccessStatusCode)
                return new List<UserInformationViewModel>();

            var result = await response.Content.ReadAsAsync<List<UserInformationViewModel>>();
            if (result != null && result.Any())
            {
                return result;
            };

            return new List<UserInformationViewModel>();
        }

        private bool CheckEmailFormat(string inputValue)
        {
            const string pattern =
                @"^(?!\.)(""([^""\r\\]|\\[""\r\\])*""|" + @"([-a-z0-9!#$%&'*+/=?^_`{|}~]|(?<!\.)\.)*)(?<!\.)" +
                @"@[a-z0-9][\w\.-]*[a-z0-9]\.[a-z][a-z\.]*[a-z]$";
            var regex = new Regex(pattern, RegexOptions.IgnoreCase);
            var match = regex.Match(inputValue);
            return match.Success;
        }

        [DirectoryServicesPermission(System.Security.Permissions.SecurityAction.Demand, Unrestricted = true)]
        private UserInformationViewModel ToUser(SearchResult r)
        {
            var user = new UserInformationViewModel();

            if (r.Properties["sAMAccountName"] != null && r.Properties["sAMAccountName"].Count > 0)
            {
                user.UserName = r.Properties["sAMAccountName"][0].ToString();
            }

            if (r.Properties["mail"] != null && r.Properties["mail"].Count > 0)
            {
                user.Email = r.Properties["mail"][0].ToString();
            }

            if (r.Properties["displayName"] != null && r.Properties["displayName"].Count > 0)
            {
                user.DisplayName = r.Properties["displayName"][0].ToString();
            }

            if (r.Properties["givenName"] != null && r.Properties["givenName"].Count > 0)
            {
                user.FirstName = r.Properties["givenName"][0].ToString();
            }

            if (r.Properties["sn"] != null && r.Properties["sn"].Count > 0)
            {
                user.LastName = r.Properties["sn"][0].ToString();
            }

            if (r.Properties["thumbnailPhoto"] != null && r.Properties["thumbnailPhoto"].Count > 0)
            {
                user.ThumbnailPhoto = (byte[])r.Properties["thumbnailPhoto"][0];
            }

            return user;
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
    }
}
