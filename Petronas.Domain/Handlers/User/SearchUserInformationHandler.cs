using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class SearchUserInformationHandler : BaseHandler, ICommandHandler<SearchUserCommand, PaginatedResult<UserInformationViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public SearchUserInformationHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IApplicationSignInManager signInManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
            _signInManager = signInManager;
        }

        public async Task<PaginatedResult<UserInformationViewModel>> ExecuteAsync(SearchUserCommand request)
        {
            PaginatedResult<UserInformationViewModel> result;
            var credentialSource = GetCredetialSourceSearch(request.CredentialSourceId);
            bool isInvalidCredentialSource = false;
            if (credentialSource != null)
            {
                isInvalidCredentialSource = string.IsNullOrEmpty(credentialSource.UserName) ||
                    string.IsNullOrEmpty(credentialSource.Password) ||
                    string.IsNullOrEmpty(credentialSource.ConnectionString);
            }
            if (credentialSource == null || isInvalidCredentialSource)
            {
                result = await SearchUserInDb(request, credentialSource);
            }
            else
            {
                if (request.CredentialSourceId == null)
                {
                    var existsUser = await SearchUserInDb(request, credentialSource);

                    if (existsUser.TotalCount > 0)
                        result = existsUser;
                    else
                        result = await SearchUserFromAdAndDb(request, credentialSource);
                }
                else
                {
                    var credentialSourceChoose =
                        unitOfWork.CredentialSourceRepository.GetQueryById(request.CredentialSourceId.Value).FirstOrDefault();
                    if (credentialSourceChoose != null)
                    {
                        var domainName = credentialSourceChoose.DomainName;

                        var credentialInfoChoose = GlobalStaticCache.ListCredentialSources
                            .FirstOrDefault(m =>
                            {
                                return m.DomainName.Equals(domainName, StringComparison.CurrentCultureIgnoreCase);
                            });

                        if (credentialInfoChoose.ConnectionString != null && credentialInfoChoose.Password != null &&
                            credentialInfoChoose.UserName != null)
                        {
                            return await SearchUserFromAdAndDbChoose(request, credentialInfoChoose);
                        }

                    }
                    result = await SearchUserInDb(request, credentialSourceChoose);
                }
            }

            return result;
        }

        private async Task<PaginatedResult<UserInformationViewModel>> SearchUserFromHsseMars(SearchUserCommand request, string domainName)
        {
            PaginatedResult<UserInformationViewModel> result;
            using (var client = new HttpClient())
            {
                var url = string.Format(
                    "https://hssemars.petronas.com/webapi/api/v1/User/SearchUserAdFromUAUC?usernameOrEmail={0}&domainName={1}&isLoadingThumbnailPhoto=true", request.Keyword, domainName);
                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return new PaginatedResult<UserInformationViewModel>(
                            request.PageNumber,
                            request.PageSize,
                            0,
                            new List<UserInformationViewModel>());

                var item = await response.Content.ReadAsAsync<UserInformationViewModel>();
                if (item != null && !string.IsNullOrEmpty(item.UserName))
                {
                    result = new PaginatedResult<UserInformationViewModel>(
                        request.PageNumber,
                        request.PageSize,
                        1,
                        new List<UserInformationViewModel>
                        {
                        new UserInformationViewModel
                        {
                            UserName = item.UserName,
                            FirstName = item.FirstName,
                            LastName = item.LastName,
                            DisplayName = item.DisplayName,
                            Email = item.Email,
                            ThumbnailPhoto = item.ThumbnailPhoto
                        }
                        });
                    return result;
                }
            }

            return new PaginatedResult<UserInformationViewModel>(
                        request.PageNumber,
                        request.PageSize,
                        0,
                        new List<UserInformationViewModel>());
        }

        private async Task<PaginatedResult<UserInformationViewModel>> SearchUserFromAdAndDbChoose(SearchUserCommand request, CredentialSource credentialInfo)
        {
            PaginatedResult<UserInformationViewModel> result;
            result = SearchUserFromAd(request, credentialInfo);
            if (result.TotalCount > 0)
            {
                return result;
            }
            else
            {
                return await SearchUserInDb(request, null);
            }
        }

        private async Task<PaginatedResult<UserInformationViewModel>> SearchUserFromAdAndDb(SearchUserCommand request, CredentialSource credentialInfo)
        {
            PaginatedResult<UserInformationViewModel> result;
            result = SearchUserFromAd(request, credentialInfo);
            if (result.TotalCount > 0)
            {
                return result;
            }
            else
            {
                var otherSourceOfUserSearchAll = await unitOfWork.CredentialSourceRepository.GetQuery()
                    .Where(cr => cr.DomainName != Constant.DefaultCredentialSource)
                    .Select(cr => cr.DomainName).ToListAsync();

                foreach (var otherSourceOfUserSearch in otherSourceOfUserSearchAll)
                {
                    var othercredentialInfo = GlobalStaticCache.ListCredentialSources
                        .FirstOrDefault(m =>
                        {
                            return m.DomainName.Equals(otherSourceOfUserSearch, StringComparison.CurrentCultureIgnoreCase);
                        });

                    if (othercredentialInfo.ConnectionString != null && othercredentialInfo.Password != null && othercredentialInfo.UserName != null)
                    {
                        var resultother = SearchUserFromAd(request, othercredentialInfo);

                        if (resultother.TotalCount > 0)
                        {
                            return resultother;
                        }
                    }
                }
                return await SearchUserInDb(request, null);
            }


        }

        private async Task<PaginatedResult<UserInformationViewModel>> SearchUserInDb(SearchUserCommand request, CredentialSource credentialInfo)
        {
            var pageIndex = request.PageNumber;
            string keyword = request.Keyword;
            var defaultRoles = string.IsNullOrEmpty(request.DefaultRole) ? new List<string>() : request.DefaultRole.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();

            var q = unitOfWork.UserRepository.GetQuery(request.IncludeInactive);

            if (request.CredentialSourceId != null && request.CredentialSourceId.Value != Guid.Empty)
            {
                q = q.Where(t => t.CredentialSourceId == request.CredentialSourceId);
            }

            if (request.IsActive.HasValue)
                q = q.Where(c => c.IsActive == request.IsActive.Value);

            if (request.IsFilterCurrentOpu)
            {
                var currentOpuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
                q = q.Where(c => c.MDEnterpriseUserMappings.Any(n => n.MDEnterpriseId == currentOpuId));
            }
            //Vietvh: Support search user requied multiple role.
            q = request.IsUserHasMultipleRole ? q.Where(c => defaultRoles.All(n => c.Roles.Select(d => d.Role.Name).Contains(n))) : q.Where(c => defaultRoles.Count == 0 || c.Roles.Any(n => defaultRoles.Contains(n.Role.Name)));

            if (credentialInfo != null)
            {
                q = q.Where(p => p.UserName.ToLower().Contains(credentialInfo.DomainName.ToLower()) || p.CredentialSourceId == credentialInfo.Id);
            }

            //if(request.OpuId.HasValue)
            //{
            //    q = q.Where(m => m.MDEnterpriseUserMappings.Any(n => n.MDEnterpriseId == request.OpuId.Value));
            //}

            var query = q.Where(m => (string.IsNullOrEmpty(keyword)
                             || m.UserName.Contains(keyword)
                             || m.FirstName.Contains(keyword)
                             || m.LastName.Contains(keyword)
                             || m.DisplayName.Contains(keyword)
                             || m.Email.Contains(keyword))
                             && (!request.OpuId.HasValue || m.MDEnterpriseUserMappings.Any(n => n.MDEnterpriseId == request.OpuId.Value)))
                .Select(m => new UserInformationViewModel
                {
                    Id = m.Id,
                    UserName = m.UserName,
                    DisplayName = m.DisplayName,
                    Email = m.Email,
                    ListUserRoles = m.Roles.Select(s => s.Role.Name),
                    ListOpus = m.MDEnterpriseUserMappings.Select(s => new OpuModel()
                    {
                        OpuId = s.MDEnterpriseId,
                        OpuName = s.MDEnterprise.Name
                    }),
                    SuperiorLevel1 = m.SuperiorLevel1
                });

            // Order By
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.Email);

            int total = await query.CountAsync();

            var result = await query.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();
            
            return new PaginatedResult<UserInformationViewModel>(
                     request.PageNumber,
                     request.PageSize,
                     total,
                     result);
        }

        private PaginatedResult<UserInformationViewModel> SearchUserFromAd(SearchUserCommand request, CredentialSource credentialInfo)
        {
            var users = unitOfWork.UserRepository.GetQuery(true);
            NewADHelper adHelper = new NewADHelper();

            PaginatedResult<UserInformationViewModel> result = new PaginatedResult<UserInformationViewModel>(
                        request.PageNumber,
                        request.PageSize,
                        0,
                        new List<UserInformationViewModel>());

            if (request.IsCheckUser)
            {
                if (credentialInfo != null)
                {
                    var adUserInfo = adHelper.SearchExactAd(request.Keyword, credentialInfo.ConnectionString, credentialInfo.UserName, credentialInfo.Password, true);
                    if (adUserInfo != null)
                    {
                        result = new PaginatedResult<UserInformationViewModel>(
                        request.PageNumber,
                        request.PageSize,
                        1,
                        new List<UserInformationViewModel>()
                        {
                            adUserInfo
                        });
                    }
                }
            }
            else
            {
                if (credentialInfo != null)
                    result = adHelper.Search(request.Keyword, 20, true, credentialInfo.ConnectionString,
                        credentialInfo.UserName, credentialInfo.Password, request);
            }

            //add domain to username
            if (request.IncludeInactive)
            {
                foreach (var item in result.Items)
                {
                    if (credentialInfo != null)
                    {
                        item.UserName = $"{credentialInfo.DomainName}\\{item.UserName}";
                    }
                }
            }
            else
            {
                var newList = new List<UserInformationViewModel>();
                int countRemove = 0;
                foreach (var item in result.Items)
                {
                    if (credentialInfo != null)
                    {
                        item.UserName = $"{credentialInfo.DomainName}\\{item.UserName}";
                    }

                    var user = users.Where(c => c.UserName == item.UserName).FirstOrDefault();
                    if (user == null || (user != null && user.IsActive))
                    {
                        newList.Add(item);
                    }
                    else
                    {
                        countRemove++;
                    }
                }
                result.Items = newList.ToArray();
                result.TotalCount = result.TotalCount - countRemove;
            }



            return result;
        }

        private CredentialSource GetCredetialSourceSearch(Guid? credentialSourceId)
        {
            if (credentialSourceId.HasValue && credentialSourceId.Value == Guid.Empty)
            {
                return null;
            }
            CredentialSource credentialInfo = null;
            if (credentialSourceId.HasValue)
            {
                credentialInfo = GlobalStaticCache.ListCredentialSources
                .FirstOrDefault(m =>
                {
                    return m.Id == credentialSourceId.Value;
                });

            }
            else
            {
                var defaultSourceOfUserSearch = ConfigurationManager.AppSettings.Get(Constant.Configuration.DefaultSourceOfUserSearch);
                credentialInfo = GlobalStaticCache.ListCredentialSources
                .FirstOrDefault(m =>
                {
                    return m.DomainName.Equals(defaultSourceOfUserSearch, StringComparison.CurrentCultureIgnoreCase);
                });
            }
            return credentialInfo;
        }
    }
}
