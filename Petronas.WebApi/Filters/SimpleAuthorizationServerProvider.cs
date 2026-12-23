using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Model;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using Petronas.WebApi.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Petronas.WebApi.Filters
{
    ///<Summary>
    /// 
    ///</Summary>
    public class SimpleAuthorizationServerProvider : OAuthAuthorizationServerProvider
    {

        #region Methods

        /// <summary>
        ///     <inheritdoc />
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public override Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            var pwValues = context.Parameters.Get("password");
            var grantType = context.Parameters.Get("grant_type");
            if (grantType != GrantTypeConstant.AzureAd && string.IsNullOrWhiteSpace(pwValues))
            {
                context.SetError("invalid_password", "Password is null or empty");
                return Task.FromResult<object>(null);
            }
            var uhseId = context.Parameters.Get("userfromhsse");
            if (!string.IsNullOrWhiteSpace(uhseId))
            {
                var userName = context.Parameters.Get("userName");
                if (string.IsNullOrWhiteSpace(userName))
                {
                    context.SetError("invalid_user", "User name is null or empty");
                    return Task.FromResult<object>(null);
                }
                try
                {
                    if (!string.IsNullOrEmpty(uhseId) && uhseId != "undefined" && EncryptionHelper.Decrypt(uhseId) != userName)
                    {
                        context.SetError("invalid_user", "Error login for UHSE user");
                        return Task.FromResult<object>(null);
                    }
                }
                catch (Exception)
                {
                    context.SetError("invalid_user", "Error login for UHSE user");
                    return Task.FromResult<object>(null);
                }
                context.OwinContext.Set<string>("UserFromHSSE", uhseId);
            }

            var utoken = context.Parameters.Get("ebsafetoken");
            if (!string.IsNullOrWhiteSpace(utoken))
            {
                context.OwinContext.Set<string>("eBSAFEToken", utoken);
            }


            string clientId;
            string clientSecret;

            if (!context.TryGetBasicCredentials(out clientId, out clientSecret))
                context.TryGetFormCredentials(out clientId, out clientSecret);

            if (context.ClientId == null)
            {
                //Remove the comments from the below line context.SetError, and invalidate context 
                //if you want to force sending clientId/secrects once obtain access tokens. 
                context.Validated();
                context.SetError("invalid_clientId", "ClientId should be sent.");
                return Task.FromResult<object>(null);
            }

            using (IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
            {
                // Find client using client_id received from client.
                var clientItem = unitOfWork.AuditClientRepository.GetQueryWithInactive(d => d.Name == context.ClientId)
                    .FirstOrDefault();

                if (clientItem == null)
                {
                    context.SetError("invalid_clientId",
                        string.Format($"Client {HttpUtility.HtmlEncode(context.ClientId)} is not registered in the system."));
                    return Task.FromResult<object>(null);
                }

                if (!clientItem.IsActive)
                {
                    context.SetError("invalid_clientId", "Client is inactive.");
                    return Task.FromResult<object>(null);
                }

                if (clientItem.ApplicationType == EnumCommon.ApplicationTypes.NativeConfidential)
                {
                    if (string.IsNullOrWhiteSpace(clientSecret))
                    {
                        context.SetError("invalid_clientId", "Client secret should be sent.");
                        return Task.FromResult<object>(null);
                    }

                    if (clientItem.Secret != CommonHelper.GetHash(clientSecret))
                    {
                        context.SetError("invalid_clientId", "Client secret is invalid.");
                        return Task.FromResult<object>(null);
                    }
                }

                context.OwinContext.Set("as:clientAllowedOrigin", clientItem.AllowedOrigin);
                context.OwinContext.Set("as:clientRefreshTokenLifeTime", clientItem.RefreshTokenLifeTime.ToString());
                context.Options.AccessTokenExpireTimeSpan = TimeSpan.FromDays(clientItem.RefreshTokenLifeTime);

                context.Validated();
            }

            return Task.FromResult<object>(null);
        }

        /// <summary>
        /// Called when a request to the Token endpoint arrives with a "grant_type" of "password".
        /// This occurs when the user has provided name and password credentials directly into the client application's user interface, and the client application is using those to acquire an "access_token"
        /// and optional "refresh_token". If the web application supports the resource owner credentials grant type it must validate the context.Username and context.Password as appropriate.
        /// To issue an access token the context.Validated must be called with a new ticket containing the claims about the resource owner which should be associated with the access token.
        /// The application should take appropriate measures to ensure that the endpoint isn’t abused by malicious callers. The default behavior is to reject this grant type
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            var userName = context.UserName;
            var password = context.Password;
            bool isAutoLoginFromHSSE = false;
            bool isAutoLoginFromeBSAFEToken = false;
            bool isAccessOtherUser = false;
            var formRequest = await context.Request.ReadFormAsync();

            string utoken = context.OwinContext.Get<string>("eBSAFEToken");
            if (!string.IsNullOrEmpty(utoken) && utoken != "undefined")
            {
                isAutoLoginFromeBSAFEToken = true;
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadToken(utoken);
                var tokenS = handler.ReadToken(utoken) as JwtSecurityToken;

                var uname = tokenS.Claims.First(claim => claim.Type == "UserId").Value;

                userName = "SEARAH" + "\\" + uname;
            }

            string uid = context.OwinContext.Get<string>("UserFromHSSE");
            if (!string.IsNullOrEmpty(uid) && uid != "undefined")
            {
                isAutoLoginFromHSSE = true;
            }

            var opuId = formRequest["opuId"];
            if (!string.IsNullOrEmpty(opuId) && opuId != "undefined")
            {
                isAccessOtherUser = true;
            }


            var isTesingEnv = CommonHelper.GetAppSettingBooleanValue(Constant.Configuration.IsTestingEnv);
            if (!isTesingEnv)
            {
                bool.TryParse(formRequest[Constant.Configuration.IsTestingEnv], out isTesingEnv);
            }

            var adminPassword = CommonHelper.GetAppSetting(Constant.Configuration.AdminPassword);
            adminPassword = !string.IsNullOrEmpty(adminPassword) ? adminPassword : System.Web.Security.Membership.GeneratePassword(8, 0);

            string domain = null;
            var userNameWithoutDomain = userName;
            var arrUserName = context.UserName.Split('\\');
            if (arrUserName.Length == 2)
            {
                domain = arrUserName[0];
                userNameWithoutDomain = arrUserName[1];
            }

            UserInformationClaimModel user = null;
            using (IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
            {

                if (string.IsNullOrEmpty(domain))
                {
                    user = GetUserInformation(unitOfWork, userName);

                    if (user == null)
                    {
                        context.SetError("invalid_grant", Constant.ErrorLogin);
                        return;
                    }

                    if (user != null)
                    {
                        if (!user.IsActive)
                        {
                            context.SetError("invalid_grant", Constant.ErrorLoginInactiveUser);
                            return;
                        }
                        if (user.IsDeleted)
                        {
                            context.SetError("invalid_grant", Constant.ErrorLoginDeletedUser);
                            return;
                        }
                    }

                    if (!isTesingEnv && !isAutoLoginFromHSSE && !isAutoLoginFromeBSAFEToken && !isAccessOtherUser && adminPassword != password)
                    {
                        var applicationUser = await unitOfWork.UserRepository.FindUser(userName, password);
                        if (applicationUser == null)
                        {
                            context.SetError("invalid_grant", Constant.ErrorLoginInvalid);
                            return;
                        }
                    }

                    if (isAccessOtherUser)
                    {
                        //check mapping with user
                        var hasMapping = CheckEnterpriseUserMapping(unitOfWork, user.Id, Guid.Parse(opuId));
                        if (!hasMapping)
                        {
                            context.SetError("invalid_grant", Constant.ErrorLogin);
                            return;
                        }
                    }
                }
                else
                {
                    var ssoHelper = new SsoHelper();

                    var credentialInfo = GlobalStaticCache.ListCredentialSources.FirstOrDefault(x =>
                        string.Equals(x.DomainName, domain, StringComparison.CurrentCultureIgnoreCase)
                        || string.Equals(x.SsoDomain, domain,
                            StringComparison.CurrentCultureIgnoreCase)); // For Register form

                    // Credential source is not found
                    if (credentialInfo == null)
                    {
                        context.SetError("invalid_grant", Constant.ErrorLogin);
                        return;
                    }

                    // Correct UserName, Domain
                    if (domain != Constant.DefaultCredentialSource)
                    {
                        domain = credentialInfo.DomainName;
                        userName = userName.Replace(credentialInfo.SsoDomain, credentialInfo.DomainName);
                    }


                    //check user is existed in database or not
                    user = GetUserInformation(unitOfWork, userName, credentialInfo) ??
                           GetUserInformation(unitOfWork, userNameWithoutDomain, credentialInfo);

                    if (user == null)
                    {
                        //return error if user doesn't exist
                        context.SetError("invalid_grant", Constant.ErrorLogin);
                        return;

                    }
                    if (user != null)
                    {
                        if (!user.IsActive)
                        {
                            context.SetError("invalid_grant", Constant.ErrorLoginInactiveUser);
                            return;
                        }
                        if (user.IsDeleted)
                        {
                            context.SetError("invalid_grant", Constant.ErrorLoginDeletedUser);
                            return;
                        }
                    }

                    // Password is invalid.
                    if (!string.IsNullOrEmpty(password))
                    {
                        #region Authen by Password
                        if (!isTesingEnv && !isAutoLoginFromHSSE && !isAutoLoginFromeBSAFEToken && !isAccessOtherUser && adminPassword != password)
                        {
                            var tokenResponse = await ssoHelper.Login(userNameWithoutDomain, password,
                                credentialInfo.DomainName);
                            if (!GuidHelper.CheckValidGuid(tokenResponse))
                            {
                                context.SetError("invalid_grant", Constant.ErrorLoginInvalid);
                                return;
                            }
                        }
                        #endregion
                    }

                    if (isAccessOtherUser)
                    {
                        //check mapping with user
                        var hasMapping = CheckEnterpriseUserMapping(unitOfWork, user.Id, Guid.Parse(opuId));
                        if (!hasMapping)
                        {
                            context.SetError("invalid_grant", Constant.ErrorLogin);
                            return;
                        }
                    }
                }

                var ticket = GetClaimsTicket(context.Options.AuthenticationType, context.ClientId, user);
                context.Validated(ticket);
            }
        }

        /// <summary>
        /// Called when a request to the Token endpoint arrives with a "grant_type" of any other value.
        /// If the application supports custom grant types it is entirely responsible for determining if the request should result in an access_token.
        /// If context.Validated is called with ticket information the response body is produced in the same way as the other standard grant types.
        /// If additional response parameters must be included they may be added in the final TokenEndpoint call
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public override async Task GrantCustomExtension(OAuthGrantCustomExtensionContext context)
        {

            // Grant type.
            var grantType = context.GrantType;

            if (grantType == GrantTypeConstant.AzureB2c)
            {
                var jwtHandler = new JwtSecurityTokenHandler();
                var decodedAccessToken = jwtHandler.ReadJwtToken(context.Parameters.Get("code"));
                // Grant type is not defined.
                if (string.IsNullOrEmpty(grantType))
                {
                    context.SetError("invalid_grant", Constant.ErrorLogin);
                    return;
                }

                // Get grant type from request.
                if (!GrantTypeConstant.AzureB2c.Equals(context.GrantType, StringComparison.InvariantCultureIgnoreCase))
                {
                    context.SetError("invalid_grant", Constant.ErrorLogin);
                    return;
                }

                // Get id token submitted from client.
                var authorizationCode = context.Parameters.Get("code");
                if (string.IsNullOrEmpty(authorizationCode))
                {
                    context.SetError("invalid_grant", Constant.ErrorLogin);
                    return;
                }

                // Exchange the authorization code with authentication result asynchronously.
                var authenticationResult = await ExchangeAuthorizationCodeWithResultAsync(authorizationCode);

                if (authenticationResult == null)
                {
                    context.SetError("invalid_grant", Constant.ErrorLogin);
                    return;
                }

                // Token cannot be read.
                if (!jwtHandler.CanReadToken(authenticationResult.IdToken))
                {
                    context.SetError("invalid_grant", Constant.ErrorLogin);
                    return;
                }

                decodedAccessToken = jwtHandler.ReadJwtToken(authenticationResult.IdToken);

                // Get decoded token claims.
                var claims = decodedAccessToken.Claims;
                if (!claims.Any())
                {
                    context.SetError("invalid_grant", Constant.ErrorLogin);
                    return;
                }

                // A UPN (for example: john.doe@domain.com) consists of the user name (logon name), separator (the @ symbol),
                // and domain name (UPN suffix)
                var upn = decodedAccessToken
                    .Claims
                    .FirstOrDefault(x => x.Type.Equals("upn", StringComparison.InvariantCultureIgnoreCase))?.Value;

                // Upn is not found.
                if (string.IsNullOrEmpty(upn))
                {
                    context.SetError("invalid_grant", Constant.ErrorLogin);
                    return;
                }

                // Analyze upn into domain & username.
                var upnParts = upn.Split('@');
                if (upnParts.Length != 2)
                {
                    context.SetError("invalid_grant", Constant.ErrorLogin);
                    return;
                }

                var username = upnParts[0];
                var domain = upnParts[1];

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(domain))
                {
                    context.SetError("invalid_grant", Constant.ErrorLogin);
                    return;
                }

                using (IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
                {
                    // Find the credential source by using domain name.
                    var credentialSource = GlobalStaticCache.ListCredentialSources.FirstOrDefault(x =>
                        x.SsoDomain.Equals(domain, StringComparison.InvariantCultureIgnoreCase));

                    // Find user base on the credential source.
                    // If the credential source is not found, upn should be used for searching user.
                    // Otherwise, username with domain will be used instead.
                    UserInformationClaimModel user = null;

                    if (credentialSource == null)
                        user = GetUserInformation(unitOfWork, upn, null, false);
                    else
                    {
                        var ssoDomainedUser = $"{credentialSource.DomainName}\\{username}";
                        user = GetUserInformation(unitOfWork, ssoDomainedUser, credentialSource, false);
                    }

                    if (user == null)
                    {
                        context.SetError("invalid_grant", Constant.ErrorLogin);
                        return;
                    }

                    // No role is assigned to user.
                    if (user.ListUserRoleIds == null || !user.ListUserRoleIds.Any())
                    {
                        context.SetError("invalid_grant", Constant.ErrorLogin);
                        return;
                    }

                    var authenticationTicket =
                        GetClaimsTicket(context.Options.AuthenticationType, context.ClientId, user);
                    context.Validated(authenticationTicket);
                }
            }

            // Azure - AD
            else if (grantType == GrantTypeConstant.AzureAd)
            {
                var email = string.Empty;
                if (!string.IsNullOrEmpty(context.Parameters.Get("idToken")))
                {
                    var decodedIdToken = new JwtSecurityTokenHandler().ReadJwtToken(context.Parameters.Get("idToken"));
                    email = decodedIdToken.Claims.Where(t => t.Type == "email").Select(t => t.Value).FirstOrDefault();
                }
                else if (!string.IsNullOrEmpty(context.Parameters.Get("code")))
                {
                    var userProfile = await GetUserProfile(context.Parameters.Get("code"));
                    if (userProfile != null)
                    {
                        email = userProfile.Mail;
                    }
                    else
                    {
                        email = EncryptionHelper.Decrypt(context.Parameters.Get("code"));
                    }
                }
                //else if (context.Parameters.Get("password") != null)
                //{
                //    email = context.Parameters.Get("userName");
                //}
                if (!string.IsNullOrEmpty(email))
                {
                    using (IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
                    {
                        if (string.IsNullOrEmpty(email))
                        {
                            context.SetError("invalid_grant", Constant.ErrorLogin);
                        }
                        var user = GetUserInformation(unitOfWork, email, null, false);

                        if (user == null)
                        {
                            context.SetError("invalid_grant", Constant.ErrorLogin);
                            return;
                        }
                        if (user != null)
                        {
                            if (!user.IsActive)
                            {
                                context.SetError("invalid_grant", Constant.ErrorLoginInactiveUser);
                                return;
                            }
                            if (user.IsDeleted)
                            {
                                context.SetError("invalid_grant", Constant.ErrorLoginDeletedUser);
                                return;
                            }
                        }

                        // No role is assigned to user.
                        if (user.ListUserRoleIds == null || !user.ListUserRoleIds.Any())
                        {
                            context.SetError("invalid_grant", Constant.ErrorLoginMissingRole);
                            return;
                        }

                        var authenticationTicket =
                            GetClaimsTicket(context.Options.AuthenticationType, context.ClientId, user);
                        context.Validated(authenticationTicket);
                    }
                }
            }
        }

        /// <summary>
        ///     Get user information from username & credential source.
        /// </summary>
        /// <param name="unitOfWork"></param>
        /// <param name="userName"></param>
        /// <param name="credentialInfo"></param>
        /// <param name="autoDetectCredential">If credential info is not set and autoDetectCredential </param>
        /// <returns></returns>
        protected virtual UserInformationClaimModel GetUserInformation(IPetronasUnitOfWork unitOfWork, string userName,
            CredentialSource credentialInfo = null, bool autoDetectCredential = true)
        {
            Guid? credentialSourceId = null;
            if (credentialInfo != null)
                credentialSourceId = credentialInfo.Id;
            else if (autoDetectCredential)
            {
                credentialSourceId = unitOfWork.CredentialSourceRepository
                    .GetQuery(w => w.DomainName == Constant.DefaultCredentialSource)
                    .Select(s => s.Id)
                    .FirstOrDefault();
            }

            var emailLower = userName.ToLower();

            var emailWithMy = emailLower;
            var emailWithoutMy = emailLower;
            if (emailLower.EndsWith(".my"))
            {
                emailWithoutMy = emailLower.Replace(".my", string.Empty);
            }

            if (emailLower.EndsWith(".com"))
            {
                emailWithMy = emailLower + ".my";
            }

            var lstEmails = new List<string>()
                    {
                        emailWithoutMy, emailWithMy, userName
                    }.Distinct();

            var userQuery = unitOfWork.UserRepository.GetQuery(m => m.UserName == userName);
            if (!userQuery.Any() && !string.IsNullOrEmpty(userName))
            {
                var existsBackslash = Regex.IsMatch(userName, @"\\");
                if (existsBackslash)
                {
                    userName = userName.Split(new char[] { '\\' })[1];
                    userQuery = unitOfWork.UserRepository.GetQuery(m => m.UserName == userName);
                }
                else
                {
                    userQuery = unitOfWork.UserRepository.GetQuery(m => lstEmails.Contains(m.Email));

                    if (!userQuery.Any())
                    {
                        if (!string.IsNullOrEmpty(userName) && userName.Contains("@"))
                        {
                            var userNameSplit = userName.Split('@');
                            var domain = userNameSplit.Last();
                            if (!string.IsNullOrEmpty(domain) && domain.Contains("searah"))
                            {
                                var petronasUser = $"SEARAH\\{userNameSplit.FirstOrDefault()}";
                                userQuery = unitOfWork.UserRepository.GetQuery(m => m.UserName == petronasUser);
                            }
                        }
                    }
                }
            }
            if (!userQuery.Any())
            {
                userQuery = unitOfWork.UserRepository.GetQueryWithDeleted().Where(t => lstEmails.Contains(t.Email) || lstEmails.Contains(t.UserName));
            }

            var result = userQuery
                .Select(m => new UserInformationClaimModel
                {
                    Id = m.Id,
                    Domain = m.CredentialSource.DomainName,
                    UserName = m.UserName,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    DisplayName = m.DisplayName,
                    Email = m.Email,
                    LastLoginDate = m.LastLoginDate,
                    ListUserRoles = m.Roles.Select(n => n.Role.Name),
                    ListUserRoleIds = m.Roles.Select(n => n.RoleId),
                    MdEnterprises = m.MDEnterpriseUserMappings.OrderBy(t => t.MDEnterprise.Order)
                        .ThenBy(t => t.MDEnterprise.InsertedAt)
                        .Select(n => new OpuInfo
                        {
                            Id = n.MDEnterpriseId,
                            Name = n.MDEnterprise.Name
                        }),
                    CredentialSourceId = m.CredentialSourceId,
                    Pin = m.Pin,
                    LastLoginEnterpriseId = m.LastLoginEnterpriseId,
                    IsDeleted = m.IsDeleted,
                    IsActive = m.IsActive,
                })
                .FirstOrDefault();

            if (result != null)
            {
                if (result.CredentialSourceId == null)
                    result.CredentialSourceId = credentialSourceId;

                var currentDate = DateTime.Now.Date;
                var lstCurrentFeedbackIds = unitOfWork.MDFiveStarRatingRepository
                                                .GetQuery(t => t.MDFiveStarTenant.TenantName.ToLower().Contains("uauc") && t.StartDate <= currentDate && t.EndDate >= currentDate).Select(t => t.Id).ToList();

                if (!lstCurrentFeedbackIds.Any())
                {
                    result.IsShowFiveStarFeedback = false;
                }
                else
                {
                    result.IsShowFiveStarFeedback = !unitOfWork.FiveStarRatingSubmissionRepository
                                               .GetQuery()
                                               .Any(x => lstCurrentFeedbackIds.Contains(x.MDFiveStarRatingId.Value)
                                                           && x.UserId == result.Id);

                }
            }

            return result;
        }

        /// <summary>
        ///     Get user authentication ticket.
        /// </summary>
        /// <param name="authenticationType"></param>
        /// <param name="clientId"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        protected virtual AuthenticationTicket GetClaimsTicket(string authenticationType, string clientId,
            UserInformationClaimModel user)
        {

            using (IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
            {
                // Push info to Addition respon
                var userDb = unitOfWork.UserRepository.GetQuery(t => t.Email == user.Email && t.UserName == user.UserName).FirstOrDefault();
                if (userDb != null)
                {
                    userDb.LastLoginDate = DateTime.Now;
                    unitOfWork.UserRepository.Update(userDb);
                    unitOfWork.SaveChanges();
                }
            }

            //identity => All info will push to "access_token"
            var identity = new ClaimsIdentity(authenticationType);
            AddClaim(identity, ClaimTypes.NameIdentifier, user.Id);
            AddClaim(identity, ClaimTypes.Name, user.UserName);
            AddClaim(identity, ClaimTypes.Email, user.Email);
            AddClaim(identity, Constant.UserClaimType.UserId, user.Id);
            AddClaim(identity, Constant.UserClaimType.Sub, user.UserName);
            AddClaim(identity, Constant.UserClaimType.UserInformation, GetSerializeObject(user));

            //properties => All info will push to "access_token"
            var properties = new Dictionary<string, string>();
            AddProperty(properties, Constant.UserClaimType.ClientId, clientId);
            AddProperty(properties, Constant.UserClaimType.UserId, user.Id);
            AddProperty(properties, Constant.UserClaimType.UserInformation,
                GetSerializeObject(user)); // Don't Serialize all property to client

            //result
            var props = new AuthenticationProperties(properties);
            var ticket = new AuthenticationTicket(identity, props);
            return ticket;
        }

        private string GetSerializeObject(object value)
        {
            return value != null
                ? JsonConvert.SerializeObject(value,
                    new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() })
                : null;
        }

        private void AddProperty(Dictionary<string, string> properties, string type, object value)
        {
            if (value == null) return;

            var valueInString = value.ToString();
            if (!string.IsNullOrEmpty(valueInString)) properties.Add(type, valueInString);
        }

        private void AddClaim(ClaimsIdentity identity, string type, object value)
        {
            if (value == null) return;

            var valueInString = value.ToString();
            if (!string.IsNullOrEmpty(valueInString)) identity.AddClaim(new Claim(type, valueInString));
        }
        ///<Summary>
        /// 
        ///</Summary>
        public override Task GrantRefreshToken(OAuthGrantRefreshTokenContext context)
        {
            var originalClient = context.Ticket.Properties.Dictionary[Constant.UserClaimType.ClientId];
            var currentClient = context.ClientId;

            if (originalClient != currentClient)
            {
                context.SetError("invalid_clientId", "Refresh token is issued to a different clientId.");
                return Task.FromResult<object>(null);
            }


            using (IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
            {
                var userName = context.Ticket.Identity.Name;
                var user = GetUserInformation(unitOfWork, userName);

                var ticket = GetClaimsTicket(context.Ticket.Identity.AuthenticationType, context.ClientId, user);
                ticket.Identity.AddClaim(new Claim("newClaim", Guid.NewGuid().ToString()));
                context.Validated(ticket);
            }

            return Task.FromResult<object>(null);
        }
        ///<Summary>
        /// 
        ///</Summary>
        public override Task TokenEndpoint(OAuthTokenEndpointContext context)
        {
            foreach (var property in context.Properties.Dictionary)
            {
                context.AdditionalResponseParameters.Add(property.Key, property.Value);
            }
            var s = Task.FromResult<object>(null);

            return s;
        }

        /// <summary>
        /// Exchange azure b2c authorization code with authentication result asynchronously.
        /// </summary>
        /// <returns></returns>
        protected virtual async Task<AuthenticationResultModel> ExchangeAuthorizationCodeWithResultAsync(string code)
        {
            // Get the azure b2c client secret.
            var clientId = ConfigurationManager.AppSettings.Get("ida:ClientId");
            var clientSecret = ConfigurationManager.AppSettings.Get("ida:clientSecret");
            var authorizationServerUrl = ConfigurationManager.AppSettings.Get("ida:idServerUrl");
            var redirectUrl = ConfigurationManager.AppSettings.Get("ida:redirectUrl");

            var httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(authorizationServerUrl);

            var contents = new List<KeyValuePair<string, string>>();
            contents.Add(new KeyValuePair<string, string>("grant_type", "authorization_code"));
            contents.Add(new KeyValuePair<string, string>("client_id", clientId));
            contents.Add(new KeyValuePair<string, string>("client_secret", clientSecret));
            contents.Add(new KeyValuePair<string, string>("code", code));
            contents.Add(new KeyValuePair<string, string>("redirect_uri", redirectUrl));

            // Get http response message.
            var httpResponseMessage = await httpClient.PostAsync("", new FormUrlEncodedContent(contents));

            if (httpResponseMessage == null || !httpResponseMessage.IsSuccessStatusCode)
                return null;

            var httpResponseContent = httpResponseMessage.Content;
            if (httpResponseContent == null)
                return null;

            var authenticationResult = await httpResponseContent.ReadAsAsync<AuthenticationResultModel>();
            if (authenticationResult == null)
                return null;

            return authenticationResult;

        }

        private async Task<UserProfileAad> GetUserProfile(string token)
        {
            var url = "https://graph.microsoft.com/v1.0/me";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var user = JsonConvert.DeserializeObject<UserProfileAad>(json);
                    return user;
                }
                else
                {
                    return null;
                }
            }
        }

        public class UserProfileAad
        {
            public string OdataContext { get; set; }
            public List<string> BusinessPhones { get; set; }
            public string DisplayName { get; set; }
            public string GivenName { get; set; }
            public string JobTitle { get; set; }
            public string Mail { get; set; }
            public string MobilePhone { get; set; }
            public string OfficeLocation { get; set; }
            public string PreferredLanguage { get; set; }
            public string Surname { get; set; }
            public string UserPrincipalName { get; set; }
            public string Id { get; set; }
        }

        #endregion

        #region login with other user
        protected virtual bool CheckEnterpriseUserMapping(IPetronasUnitOfWork unitOfWork, Guid userId,
           Guid enterpriseId)
        {
            var hasMapping = unitOfWork.MDEnterpriseUserMappingRepository.GetQuery().Any(c => c.UserId == userId && c.MDEnterpriseId == enterpriseId);
            return hasMapping;
        }
        #endregion
    }
}