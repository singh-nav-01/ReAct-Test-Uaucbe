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
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.DirectoryServices.Protocols;
using System.Diagnostics.CodeAnalysis;


namespace Petronas.Domain.Helpers
{
    public class NewADHelper
    {
        public UserInformationViewModel GetUserInformation(
            string domainConnection,
            string username,
            string userName,
            string password)
        {
            using (var connection = OpenConnection(
                domainConnection,
                userName,
                password))
            {
                var request = new SearchRequest(
                    "DC=pmaoffshore,DC=com",
                    $"(&(sAMAccountName={username})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840113556.1.4.803:=2)))",
                    SearchScope.Subtree,
                    "givenName",
                    "sAMAccountName",
                    "displayName",
                    "mail",
                    "objectGUID",
                    "objectSid",
                    "objectCategory",
                    "memberOf",
                    "distinguishedName",
                    "telephoneNumber",
                    "thumbnailPhoto",
                    "employeeNumber",
                    "middleName",
                    "sn",
                    "title",
                    "company",
                    "department"
                );


                var response =
                    (SearchResponse)connection.SendRequest(request);


                if (response.Entries.Count == 0)
                    return null;


                return ToUser(response.Entries[0]);
            }
        }


        public UserInformationViewModel GetValidUser(
            string domainConnection,
            string username,
            string userName,
            string password)
        {
            using (var connection = OpenConnection(
                domainConnection,
                userName,
                password))
            {
                var request = new SearchRequest(
                    "DC=pmaoffshore,DC=com",
                    $"(&(sAMAccountName={username})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                    SearchScope.Subtree,
                    "givenName",
                    "sn",
                    "sAMAccountName",
                    "displayName",
                    "mail",
                    "objectGUID",
                    "objectSid",
                    "objectCategory",
                    "memberOf",
                    "distinguishedName",
                    "telephoneNumber",
                    "thumbnailPhoto",
                    "employeeNumber"
                );


                var response =
                    (SearchResponse)connection.SendRequest(request);


                if (response.Entries.Count == 0)
                    return null;


                return ToUser(response.Entries[0]);
            }
        }


        public PaginatedResult<UserInformationViewModel> Search(
            string term,
            int limit,
            bool userOnly,
            string connectionString,
            string userName,
            string password,
            SearchCommand searchCommand)
        {
            if (string.IsNullOrEmpty(term))
            {
                return new PaginatedResult<UserInformationViewModel>(
                    searchCommand.PageNumber,
                    searchCommand.PageSize,
                    0,
                    new List<UserInformationViewModel>());
            }


            using (var connection =
                OpenConnection(connectionString, userName, password))
            {

                const string pattern = "['\"]";

                var isExactly = true;

                var resultTermCheck =
                    Regex.Replace(term, pattern, ";##");

                var resultTerm =
                    Regex.Replace(term, pattern, string.Empty);

                var isEmail =
                    CheckEmailFormat(resultTerm);


                if (!string.IsNullOrEmpty(resultTermCheck))
                {
                    isExactly =
                        resultTermCheck.Contains(";##");
                }


                string filter;


                if (isExactly)
                {
                    //(sAMAccountName={0})(displayName={0})(anr={0})(objectCategory=User)
                    //(sAMAccountName=*{0}*)(displayName=*{0}*)(anr=*{0}*)
                    if (!isEmail)
                    {
                        filter =
                            string.Format(
                                userOnly
                                ?
                                "(&(|(anr={0})(objectCategory=User))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))"
                                :
                                "(&(|(anr={0}))(|(objectCategory=User))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                                resultTerm);
                    }
                    else
                    {
                        filter =
                            string.Format(
                                "(&(mail={0})(|(objectCategory=User))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                                resultTerm);
                    }
                }
                else
                {
                    if (!isEmail)
                    {
                        filter =
                            string.Format(
                                userOnly
                                ?
                                "(&(|(sAMAccountName={0}*)(displayName={0}*)(givenName={0}*)(sn={0}*)(mail={0}*))(objectCategory=User)(!(userAccountControl:1.2.840.113556.1.4.803:=2)))"
                                :
                                "(&(|(sAMAccountName={0}*)(displayName={0}*)(givenName={0}*)(sn={0}*)(mail={0}*))(|(objectCategory=User))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                                term);
                    }
                    else
                    {
                        filter =
                            string.Format(
                                "(&(mail=*{0}*)(|(objectCategory=User))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                                term);
                    }
                }


                var request = new SearchRequest(
                    "DC=pmaoffshore,DC=com",
                    filter,
                    SearchScope.Subtree,
                    "givenName",
                    "sn",
                    "sAMAccountName",
                    "displayName",
                    "mail",
                    "objectGUID",
                    "objectSid",
                    "objectCategory",
                    "memberOf",
                    "distinguishedName",
                    "department",
                    "physicalDeliveryOfficeName",
                    "company",
                    "telephoneNumber",
                    "thumbnailPhoto"
                );


                var response =
                    (SearchResponse)connection.SendRequest(request);


                var resultFilter =
                    response.Entries
                    .Cast<SearchResultEntry>()
                    .Where(x => x.Attributes.Contains("mail"))
                    .Where(x => !string.IsNullOrEmpty(GetAttribute(x, "mail")))
                    .Select(ToUser)
                    .ToList();


                var total =
                    resultFilter.Count();


                var finalResult =
                    resultFilter
                    .Skip(searchCommand.PageNumber *
                          searchCommand.PageSize)
                    .Take(searchCommand.PageSize)
                    .ToList();


                return new PaginatedResult<UserInformationViewModel>(
                    searchCommand.PageNumber,
                    searchCommand.PageSize,
                    total,
                    finalResult);
            }
        }
        public UserInformationViewModel SearchExactAd(
    string user,
    string connectionString,
    string domainUserName,
    string domainPassword,
    bool includeThumbnailPhoto = false)
        {
            if (string.IsNullOrEmpty(user))
                return null;


            if (user.Contains("\\"))
            {
                user = user.Remove(
                    0,
                    user.LastIndexOf("\\", StringComparison.Ordinal) + 1);
            }


            using (var connection =
                OpenConnection(
                    connectionString,
                    domainUserName,
                    domainPassword))
            {

                string filter;


                if (!CheckEmailFormat(user))
                {
                    filter =
                        string.Format(
                            "(&(sAMAccountName={0})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                            user);
                }
                else
                {
                    filter =
                        string.Format(
                            "(&(mail={0})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                            user);
                }


                var attributes = new List<string>
                {
                    "givenName",
                    "sn",
                    "sAMAccountName",
                    "displayName",
                    "mail",
                    "objectGUID",
                    "objectSid",
                    "objectCategory",
                    "memberOf",
                    "distinguishedName",
                    "telephoneNumber",
                    "manager"
                };


                if (includeThumbnailPhoto)
                {
                    attributes.Add("thumbnailPhoto");
                }


                var request =
                    new SearchRequest(
                        "DC=pmaoffshore,DC=com",
                        filter,
                        SearchScope.Subtree,
                        attributes.ToArray());


                var response =
                    (SearchResponse)connection.SendRequest(request);


                if (response.Entries.Count == 0)
                    return null;


                var result =
                    response.Entries[0];


                if (result.Attributes.Contains("mail"))
                {
                    var email =
                        GetAttribute(result, "mail");


                    if (!string.IsNullOrEmpty(email))
                    {
                        return ToUser(result);
                    }
                }
                else
                {
                    return ToUser(result);
                }


                return null;
            }
        }



        public List<UserInformationViewModel> SearchAdUsers(
            List<string> usernames,
            List<string> emails,
            string connectionString,
            string domainUserName,
            string domainPassword,
            bool includeThumbnailPhoto = false)
        {
            var filterUserCommand =
                new StringBuilder();


            if (usernames != null && usernames.Any())
            {
                foreach (var username in usernames
                    .Where(x => !string.IsNullOrWhiteSpace(x)))
                {
                    var user = username;


                    if (user.Contains("\\"))
                    {
                        user =
                            user.Substring(
                                user.LastIndexOf("\\",
                                StringComparison.Ordinal) + 1);
                    }


                    filterUserCommand.Append(
                        $"(sAMAccountName={user})");
                }
            }


            if (emails != null && emails.Any())
            {
                foreach (var email in emails)
                {
                    filterUserCommand.Append(
                        $"(mail={email})");
                }
            }


            using (var connection =
                OpenConnection(
                    connectionString,
                    domainUserName,
                    domainPassword))
            {

                var attributes = new List<string>
                {
                    "givenName",
                    "sn",
                    "sAMAccountName",
                    "displayName",
                    "mail",
                    "objectGUID",
                    "objectSid",
                    "objectCategory",
                    "memberOf",
                    "distinguishedName",
                    "telephoneNumber",
                    "company",
                    "department",
                    "manager"
                };


                if (includeThumbnailPhoto)
                {
                    attributes.Add("thumbnailPhoto");
                }


                var request =
                    new SearchRequest(
                        "DC=pmaoffshore,DC=com",
                        $"(&(|{filterUserCommand})(|(objectCategory=User)(objectCategory=Group))(!(userAccountControl:1.2.840.113556.1.4.803:=2)))",
                        SearchScope.Subtree,
                        attributes.ToArray());


                var response =
                    (SearchResponse)connection.SendRequest(request);


                var users =
                    new List<UserInformationViewModel>();


                foreach (SearchResultEntry adUser in response.Entries)
                {
                    users.Add(
                        ToUser(adUser));
                }


                return users;
            }
        }
        public List<UserInformationViewModel> SearchAdUsersByCredentialSource(
    Dictionary<string, List<string>> emailsByCredentialSource,
    Dictionary<string, CredentialSource> credentialSourceNameToCredentialSource)
        {
            var users = new List<UserInformationViewModel>();

            foreach (var email in emailsByCredentialSource)
            {
                if (email.Value.Any())
                {
                    var credentialSource =
                        credentialSourceNameToCredentialSource[email.Key];

                    var result =
                        SearchUserFromHsseMarsForUpload(
                            email.Value,
                            credentialSource.ConnectionString,
                            credentialSource.UserName,
                            credentialSource.Password);

                    users.AddRange(result.Result);
                }
            }

            return users;
        }



        private async Task<List<UserInformationViewModel>>
            SearchUserFromHsseMarsForUpload(
                List<string> emails,
                string connectionString,
                string domainUserName,
                string domainPassword)
        {

            var paramGetUserAdModel =
                new ParamGetUserAdModel
                {
                    Emails = emails,
                    ConnectionString = connectionString,
                    DomainUserName = domainUserName,
                    DomainPassword = domainPassword
                };


            var url =
                ConfigurationManager
                .AppSettings
                .Get(
                    Constant.SchedulerJobConstants
                    .MarsGetUserADFromUAUCUrl)
                + "SearchUserAdForUploadUserFromUAUC";


            var parameters =
                JsonConvert.SerializeObject(paramGetUserAdModel);


            var response =
                ApiHelper.Post(
                    url,
                    parameters);


            if (!response.IsSuccessStatusCode)
            {
                return new List<UserInformationViewModel>();
            }


            var result =
                await response.Content
                .ReadAsAsync<List<UserInformationViewModel>>();


            if (result != null && result.Any())
            {
                return result;
            }


            return new List<UserInformationViewModel>();
        }



        private bool CheckEmailFormat(string inputValue)
        {
            const string pattern =
                @"^(?!\.)(""([^""\r\\]|\\[""\r\\])*""|" +
                @"([-a-z0-9!#$%&'*+/=?^_`{|}~]|(?<!\.)\.)*)" +
                @"(?<!\.)@[a-z0-9][\w\.-]*[a-z0-9]\.[a-z][a-z\.]*[a-z]$";


            var regex =
                new Regex(
                    pattern,
                    RegexOptions.IgnoreCase);


            return regex.Match(inputValue).Success;
        }



        private UserInformationViewModel ToUser(
            SearchResultEntry r)
        {
            var user =
                new UserInformationViewModel();


            user.UserName =
                GetAttribute(
                    r,
                    "sAMAccountName");


            user.Email =
                GetAttribute(
                    r,
                    "mail");


            user.DisplayName =
                GetAttribute(
                    r,
                    "displayName");


            user.FirstName =
                GetAttribute(
                    r,
                    "givenName");


            user.LastName =
                GetAttribute(
                    r,
                    "sn");
            user.ThumbnailPhoto =
                GetBinaryAttribute(
                    r,
                    "thumbnailPhoto");


            return user;
        }



        private string GetAttribute(
            SearchResultEntry entry,
            string attribute)
        {
            if (!entry.Attributes.Contains(attribute))
            {
                return null;
            }


            return entry.Attributes[attribute][0]?.ToString();
        }



        private byte[] GetBinaryAttribute(
            SearchResultEntry entry,
            string attribute)
        {
            if (!entry.Attributes.Contains(attribute))
            {
                return null;
            }


            return entry.Attributes[attribute][0] as byte[];
        }



        [SuppressMessage(
            "Microsoft.Reliability",
            "CA2000:DisposeObjectsBeforeLosingScope")]
        protected virtual LdapConnection OpenConnection(
            string connectionString,
            string username,
            string password)
        {

            var ldapHost =
                connectionString
                .Replace("LDAP://", "")
                .Replace("LDAPS://", "")
                .Split('/')[0]
                .Split(':')[0];


            var connection =
                new LdapConnection(
                    new LdapDirectoryIdentifier(
                        ldapHost,
                        636));


            connection.SessionOptions.ProtocolVersion = 3;

            connection.SessionOptions.SecureSocketLayer = true;


            connection.SessionOptions.VerifyServerCertificate +=
                (conn, cert) => true;


            connection.AuthType =
                AuthType.Basic;


            connection.Credential =
                new NetworkCredential(
                    username,
                    password);


            connection.Bind();


            return connection;
        }
    }
}