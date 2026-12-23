using Microsoft.AspNet.Identity;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Model;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.User;
using Petronas.Domain.Helpers;
using Petronas.Domain.Services;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.User;
using Petronas.Model.Entities;
using Petronas.WebApi.Filters;
using Petronas.WebApi.Models;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices.Protocols;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Web.Http;
using ApplicationUser = Petronas.Model.Entities.Identity.ApplicationUser;

namespace Petronas.WebApi.Controllers
{
    ///<Summary>
    /// 
    ///</Summary>
    public class UserController : BaseController
    {
        private readonly IUserService _userService;
        ///<Summary>
        /// 
        ///</Summary>
        public UserController(IUserService service)
        {
            _userService = service;
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/User/SearchUser")]
        [SwaggerOperation("SearchUser")]
        [SwaggerResponse(200, type: typeof(UserViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no md user profile was not found")]
        public async Task<IHttpActionResult> SearchUser([FromBody] SearchUserCommand cmd)
        {
            if (cmd == null) cmd = new SearchUserCommand();

            var userProfiles = await _userService.SearchAsync(cmd);

            if (userProfiles == null)
            {
                return NotFound();
            }

            return Ok(userProfiles);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/User/SearchADUser")]
        [SwaggerOperation("SearchADUser")]
        [SwaggerResponse(200, type: typeof(UserViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no md user profile was not found")]
        public async Task<IHttpActionResult> SearchADUser(
            [FromUri] string keyword = null,
            [FromUri] bool includeInactive = false,
            [FromUri] Guid? credentialSourceId = null,
            [FromUri] int pageNumber = 0,
            [FromUri] int pageSize = 10)
        {
            var cmd = new SearchUserCommand
            {
                Keyword = keyword,
                IncludeInactive = includeInactive,
                PageNumber = pageNumber,
                PageSize = pageSize,
            };

            var userProfiles = await _userService.SearchAsync(cmd);

            if (userProfiles == null)
            {
                return NotFound();
            }

            return Ok(userProfiles);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/User/filter")]
        public async Task<IHttpActionResult> FilterUser([FromBody] FilterUserCommand filter)
        {
            if (filter is null)
            {
                filter = new FilterUserCommand();
            }
            filter.IncludeDeleted = true;
            var userProfiles = await _userService.FilterUserAsync(filter);

            if (userProfiles == null)
            {
                return NotFound();
            }

            return Ok(userProfiles);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/User/GetUserRolesById/{id}")]
        [SwaggerOperation("GetUserRolesById")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user Profile was not found")]
        public async Task<IHttpActionResult> GetUserRolesById([FromUri] Guid id)
        {
            var cmd = new GetUserRolesByIdCommand
            {
                Id = id,
            };

            var result = await _userService.GetUserRolesById(cmd);

            if (result == null) return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Create User Profile
        /// </summary>
        /// <remarks></remarks>
        /// <param name="body">Create a  new User Profile.</param>
        /// <response code="200">successful operation</response>
        [HttpPost]
        [Route("v1/User")]
        [SwaggerOperation("CreateUser")]
        [SwaggerResponse(200, type: typeof(UserViewModel))]
        public async Task<IHttpActionResult> CreateUser([FromBody] UpdateUserProfileCommand body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new CreateUserProfileCommand
            {
                Id = body.Id, //optional
                CredentialSource = body.CredentialSource,
                UserName = body.UserName,
                FirstName = body.FirstName,
                LastName = body.LastName,
                Email = body.Email,
                LastLoginDate = body.LastLoginDate,
            };

            var userprofile = await _userService.CreateAsync(cmd);

            return Ok(userprofile);
        }

        /// <summary>
        /// Get Get Credential Source
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="includeInactive">Only admin can view inactive Items</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [AllowAnonymous]
        [Route("v1/getAllCredentialSource")]
        public async Task<IHttpActionResult> GetAllCredentialSource(
            [FromUri] bool includeInactive = false)
        {
            var items = GlobalStaticCache.ListCredentialSourceKeyValue;

            if (items == null)
                return NotFound();

            return Ok(items);
        }

        /// <summary>
        /// Get All Credential Source Include Database
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Route("v1/getAllCredentialSourceIncludeDatabase")]
        public async Task<IHttpActionResult> GetAllCredentialSourceIncludeDatabase()
        {
            var items = new List<Domain.ViewModel.Common.KeyValueViewModel>()
            {
                new Domain.ViewModel.Common.KeyValueViewModel
                {
                    Name = "Database",
                    Id = Guid.Empty.ToString(),
                    IdGuid = Guid.Empty
                }
            };

            foreach (var item in GlobalStaticCache.ListCredentialSourceKeyValue)
            {
                items.Add(new Domain.ViewModel.Common.KeyValueViewModel
                {
                    Name = item.Name,
                    IdGuid = item.IdGuid,
                    Id = item.IdGuid.ToString()
                });
            }
            return Ok(items);
        }

        /// <summary>
        /// Search User Profile
        /// </summary>
        /// <remarks></remarks>
        /// <param name="defaultRole">default role</param>
        /// <param name="keyword">The User Profile name to search, to search all leave this empty</param>
        /// <param name="includeInactive">Only admin can view inactive Items</param>
        /// <param name="pageNumber">Page number of the User Profile record. Default is 1.</param>
        /// <param name="pageSize">Number of rows to return per page. Default is 20.</param>
        /// <response code="200">successful operation</response>
        /// <response code="404">No User Profile found</response>
        [HttpGet]
        [Route("v1/User")]
        [SwaggerOperation("SearchUserProfile")]
        [SwaggerResponse(200, type: typeof(UserViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no User Profile was not found")]
        public async Task<IHttpActionResult> SearchUserProfile(
            [FromUri] string defaultRole = "",
            [FromUri] string keyword = "",
            [FromUri] bool includeInactive = false,
            [FromUri] int pageNumber = 0,
            [FromUri] int pageSize = 10)
        {
            var cmd = new SearchUserCommand
            {
                Keyword = keyword,
                IncludeInactive = includeInactive,
                PageNumber = pageNumber,
                PageSize = pageSize,
                DefaultRole = defaultRole
            };

            var result = await _userService.SearchAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        /// <summary>
        /// Get a userProfile
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="id">The id of the userProfile that needs to be retrieved</param>
        /// <param name="includeInactive">Only admin can view inactive Items</param>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("v1/User/{id}")]
        [SwaggerOperation("GetUserProfile")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user Profile was not found")]
        public async Task<IHttpActionResult> GetUserProfile(
            Guid id,
            [FromUri] bool includeInactive = false)
        {
            var cmd = new GetByIdCommand
            {
                Id = id,
                IncludeInactive = includeInactive
            };

            var result = await _userService.GetAsync(cmd);

            if (result == null) return NotFound();

            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/User/GetByEmail")]
        [SwaggerOperation("GetUserProfile")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user Profile was not found")]
        public async Task<IHttpActionResult> GetUserProfileByEmail([FromUri] string email
            )
        {
            var cmd = new GetByEmailCommand
            {
                Email = email,
            };

            var result = await _userService.GetUserInformationByEmail(cmd);

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpGet]
        [Route("v1/User/getUserInformationByUsernameOrEmail")]
        [SwaggerOperation("getUserInformationByUsernameOrEmail")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user Profile was not found")]
        public async Task<IHttpActionResult> GetUserInformationByUsernameOrEmail([FromUri] string userName, string email)
        {
            var cmd = new GetUserInformationByUsernameCommand
            {
                Username = userName,
                Email = email
            };

            var result = await _userService.GetUserInformationByUsername(cmd);

            if (result == null) return NotFound();

            return Ok(result);
        }

        /// <summary>
        /// Get a user roles
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("v1/User/GetUserRoles")]
        [SwaggerOperation("GetUserRoles")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user Profile was not found")]
        public async Task<IHttpActionResult> GetUserRoles()
        {
            var cmd = new GetUserRolesCommand();

            var lstUserRoles = await _userService.GetUserRoles(cmd);
            if (lstUserRoles == null) return NotFound();

            return Ok(lstUserRoles);
        }

        /// <summary>
        /// Get a user information
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <response code="404">Cluster not found</response>
        [HttpGet]
        [Route("v1/User/GetUserInformation")]
        [SwaggerOperation("GetUserInformation")]
        [SwaggerResponse(200, type: typeof(UserInformationClaimModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user Profile was not found")]
        public async Task<IHttpActionResult> GetUserInformation()
        {
            var cmd = new GetUserInformationCommand();

            var userInformation = await _userService.GetUserInformation(cmd);
            if (userInformation == null) return NotFound();

            return Ok(userInformation);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/User/GetUserInformationById/{id}")]
        [SwaggerOperation("GetUserInformation")]
        [SwaggerResponse(200, type: typeof(UserInformationViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user Profile was not found")]
        public async Task<IHttpActionResult> GetUserInformationById(Guid id)
        {
            var cmd = new GetUserInformationByIdCommand()
            {
                Id = id
            };

            var userInformation = await _userService.GetUserInformationById(cmd);
            if (userInformation == null) return NotFound();

            return Ok(userInformation);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/User/GetDepartmentUserByEmail")]
        [SwaggerOperation("GetDepartmentUser")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user Department was not found")]
        public async Task<IHttpActionResult> GetDepartmentUserByEmail([FromUri] string email)
        {
            var cmd = new GetUserDepartmentByEmailCommand()
            {
                Email = email
            };

            var userInformation = await _userService.GetDepartmentUserByEmail(cmd);

            return Ok(userInformation);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/User/getUserDepartmentOpu")]
        [SwaggerOperation("getUserDepartmentOpu")]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user getUserDepartmentOpu was not found")]
        public async Task<IHttpActionResult> GetUserDepartmentOpu(GetUserDepartmentOpuCommand request)
        {
            var userInformation = await _userService.GetUserDepartmentOpu(request);

            return Ok(userInformation);
        }

        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/user/load-user-by-id")]
        [SwaggerOperation("GetUserInformation")]
        [SwaggerResponse(200, type: typeof(UserInformationViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user Profile was not found")]
        public async Task<IHttpActionResult> FindUser([FromUri] GetUserInformationByIdCommand command)
        {
            var userInformation = await _userService.GetUserInformationById(command);
            if (userInformation == null) return NotFound();

            return Ok(userInformation);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpDelete]
        [Route("v1/User/DeleteUserInformationById/{id}")]
        [SwaggerOperation("DeleteUserProfile")]
        [SwaggerResponse(200, "Returns the number of userProfile deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteUserProfile(Guid id)
        {
            var cmd = new DeleteUserInformationByIdCommand()
            {
                Id = id
            };

            var deleted = await _userService.DeleteUserInformationById(cmd);

            if (!deleted)
            {
                return NotFound();
            }

            return Ok(deleted);
        }

        /// <summary>
        /// Delete userProfile
        /// </summary>
        /// <remarks>Delete all userProfile in the array. If successful it returns total count of user profile deleted.</remarks>
        /// <param name="body">List of field ids that needs to be deleted</param>
        /// <response code="404">No field were found</response>
        [HttpDelete]
        [Route("v1/User")]
        [SwaggerOperation("DeleteUserProfile")]
        [SwaggerResponse(200, "Returns the number of userProfile deleted.", typeof(int))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no field was deleted (the field(s) was not found).")]
        public async Task<IHttpActionResult> DeleteUserProfile([FromBody] Guid[] body)
        {
            var cmd = new DeleteAllByIdCommand<ApplicationUser>
            {
                Id = body
            };

            var deleted = await _userService.DeleteAsync(cmd);

            if (deleted == 0)
            {
                return NotFound();
            }

            return Ok(deleted);
        }

        /// <summary>
        /// Update an userProfile
        /// </summary>
        /// <remarks>This can only be done by the logged in user.</remarks>
        /// <param name="body">Update an userProfile</param>
        /// <response code="404"> UserProfile not found</response>
        [HttpPut]
        [Route("v1/User")]
        [SwaggerOperation("UpdateUserProfile")]
        [SwaggerResponse(200, type: typeof(UserViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If the user profile was not found")]
        public async Task<IHttpActionResult> UpdateUserProfile([FromBody] UpdateUserProfileViewModel body)
        {
            if (body == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new UpdateUserProfileCommand()
            {
                Id = body.Id, //optional
                CredentialSource = body.CredentialSource,
                UserName = body.UserName,
                FirstName = body.FirstName,
                LastName = body.LastName,
                Email = body.Email,
                LastLoginDate = body.LastLoginDate,
            };

            var result = await _userService.UpdateAsync(cmd);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        /// <summary>
        /// Create user
        /// </summary>
        /// <remarks>Note to self: users are in Petronas AD (refer SRS page 227). So maybe IAP should not save misc infos such as organisation, division, etc?. Just save the non AD info.</remarks>
        /// <response code="200">successful operation</response>
        [AllowAnonymous]
        [HttpPost]
        [Route("v1/User/CreateUpdateUser")]
        [SwaggerOperation("CreateUpdateUser")]
        public async Task<IHttpActionResult> CreateUser([FromBody] CreateUpdateUserViewModel model)
        {
            if (model == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new CreateUpdateUserCommand
            {
                Id = model.Id,
                UserName = model.UserName,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                IsActive = model.IsActive.HasValue && model.IsActive.Value,
                IsSystemAdmin = model.IsSystemAdmin.HasValue && model.IsSystemAdmin.Value,
                UserRoles = model.UserRoles,
                CredentialSourceId = model.CredentialSourceId,
                IsUserAdCreateNew = model.IsUserAdCreateNew,
                CredentialSource = model.CredentialSource,
                ThumbnailPhoto = model.ThumbnailPhoto,
                OpuIds = model.OpuIds,
                Pin = model.Pin,
                CompanyOid = model.CompanyOid,
                DepartmentId = model.DepartmentId,

                SuperiorLevel1 = model.SuperiorLevel1,
                SuperiorLevel1UserName = model.SuperiorLevel1UserName,
                SuperiorLevel1DisplayName = model.SuperiorLevel1DisplayName,
                SuperiorLevel1Email = model.SuperiorLevel1Email,
                SuperiorLevel1FirstName = model.SuperiorLevel1FirstName,
                SuperiorLevel1LastName = model.SuperiorLevel1LastName,

                IsSelfRegistration = model.IsSelfRegistration,
                SubDepartmentId = model.SubDepartmentId,
            };

            var result = await _userService.CreateUpdateUser(cmd);
            return Ok(result);
        }

        /// <summary>
        /// Logs out current logged in user session
        /// </summary>
        /// <remarks></remarks>
        /// <response code="200">successful operation</response>
        [HttpGet]
        [Route("v1/User/LogOut")]
        [SwaggerOperation("LogoutUser")]
        public virtual void LogoutUser()
        {
            throw new NotImplementedException();
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpPost]
        [Route("v1/User/updateUserAvatar")]
        [SwaggerOperation("Upload Document")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> UpdateUserAvatar()
        {
            // Check if the request contains multipart/form-data.  
            if (!Request.Content.IsMimeMultipartContent())
            {
                throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
            }

            var provider = await Request.Content.ReadAsMultipartAsync(new InMemoryMultipartFormDataStreamProvider());

            //access files  
            IList<HttpContent> files = provider.Files;

            HttpContent file1 = files[0];

            var filename = file1.Headers.ContentDisposition.FileName.Trim('\"');
            filename = Path.GetFileName(filename); // Fix for IE

            Guid referenceId = new Guid(provider.FormData["referenceId"]);

            var cmd = new UpdateProfileAvatarCommand
            {
                FileName = filename,
                FileExtension = Path.GetExtension(filename),
                FileType = file1.Headers.ContentType.MediaType,
                FileData = await file1.ReadAsByteArrayAsync(),
                ReferenceId = referenceId,
            };

            var result = await _userService.UpdateProfileAvatar(cmd);
            return Ok(result);
        }
        ///<Summary>
        /// 
        ///</Summary>
        [HttpGet]
        [Route("v1/User/getProfilePicture/{id}")]
        public async Task<HttpResponseMessage> GetProfilePicture(Guid id)
        {

            try
            {
                var cmd = new GetProfilePictureCommand()
                {
                    UserId = id
                };
                var photoViewModel = await this._userService.GetProfilePicture(cmd);
                if (photoViewModel == null || photoViewModel.ThumbnailPhoto == null)
                {
                    return new HttpResponseMessage
                    {
                        StatusCode = HttpStatusCode.NotFound,
                        Content = null
                    };
                }

                var result = new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StreamContent(new MemoryStream(photoViewModel.ThumbnailPhoto))
                };

                //Write the memory stream to HttpResponseMessage content
                result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = photoViewModel.FileUserName };
                result.Content.Headers.ContentType = new MediaTypeHeaderValue(photoViewModel.FileType);
                return result;
            }
            catch (Exception)
            {
                return new HttpResponseMessage(HttpStatusCode.NotFound);
            }
        }

        /// <summary>
        /// Create pin for user
        /// </summary>
        /// <param name="pin"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("v1/User/Pin")]
        [SwaggerOperation("Create Pin")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> CreatePin([FromBody] string pin)
        {
            if (string.IsNullOrEmpty(pin))
            {
                throw new HttpResponseException(HttpStatusCode.BadRequest);
            }
            var command = new CreatePinCommand()
            {
                Pin = pin
            };

            var result = await _userService.CreatePinAsync(command);
            if (result == false)
            {
                return BadRequest();
            }

            return Ok();
        }

        /// <summary>
        /// Update pin for user
        /// </summary>
        /// <param name="pin"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("v1/User/Pin")]
        [SwaggerOperation("Update Pin")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> UpdatePin([FromBody] string pin)
        {
            if (string.IsNullOrEmpty(pin))
            {
                throw new HttpResponseException(HttpStatusCode.BadRequest);
            }

            var command = new UpdatePinCommand()
            {
                Pin = pin
            };

            var result = await _userService.UpdatePinAsync(command);

            if (result == false)
            {
                return BadRequest();
            }

            return Ok();
        }

        /// <summary>
        /// Verify pin of user
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("v1/User/Pin/verify")]
        [SwaggerOperation("Verify Pin")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> VerifyPin([FromBody] VerifyPinCommand request)
        {
            if (request == null)
            {
                return BadRequest("Pin is incorrect. Please try to input again.");
            }

            var command = new VerifyPinCommand()
            {
                Pin = request.Pin
            };

            var result = await _userService.VerifyPinAsync(command);

            if (result == false)
            {
                return BadRequest("Pin is incorrect. Please try to input again.");
            }

            return Ok();
        }

        /// <summary>
        /// Reset pin of user
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("v1/User/Pin/resetPin")]
        [SwaggerOperation("Reset Pin")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> ResetPin([FromBody] ResetPinCommand request)
        {
            if (request == null)
            {
                return Ok(false);
            }

            var result = await _userService.ResetPinAsync(request);

            return Ok(result);
        }


        [HttpGet]
        [Route("v1/User/getTokenInformation")]
        [SwaggerOperation("GetTokenInformation")]
        [SwaggerResponse(200, type: typeof(UserViewModel))]
        [SwaggerResponse(HttpStatusCode.NotFound, "If no md user profile was not found")]
        public async Task<IHttpActionResult> GetTokenInformation([FromUri] string username, [FromUri] Guid opuId, [FromUri] string domain = "")
        {
            // check current user
            var cmd = new CheckCurrentUserHasRoleAndOpuIdCommand()
            {
                RoleName = Constant.UserRole.UAUCMobileAdministrator,
                OpuId = opuId
            };

            var result = await _userService.CheckCurrentUserHasRoleAndOpuIdAsync(cmd);
            if (!result)
            {
                return BadRequest("Current User don't have role Mobile Administrator or don't assign Opu.");
            }

            // check other user
            if (string.IsNullOrEmpty(username))
            {
                return Ok(false);
            }

            if (!string.IsNullOrEmpty(domain))
            {
                username = domain + "\\" + username;
            }
            var objectRequest = new
            {
                client_id = "hseUAUC",
                grant_type = "password",
                username = username,
                password = "",
                opuId = opuId
            };

            var urlapi = ConfigurationManager.AppSettings[Constant.Configuration.ApiUrl];
            var res = await ApiHelper.PostFormUrlEncoded(urlapi + "/api/v1/token", objectRequest);

            return Ok(res);
        }

        /// <summary>
        /// Trigger user duplicate
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("v1/User/TriggerDuplicateUsers")]
        [SwaggerOperation("TriggerDuplicateUsers")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> TriggerDuplicateUsers([FromUri] bool isStaff)
        {
            var request = new TriggerDuplicateUsersCommand()
            {
                isStaff = isStaff
            };
            var result = await _userService.TriggerDuplicateUsersAsync(request);

            return Ok(result);
        }

        /// <summary>
        /// Trigger add user not role
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("v1/User/TriggerAddUserRoles")]
        [SwaggerOperation("TriggerAddUserRoles")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> TriggerAddUserRoles()
        {
            var cmd = new TriggerAddUserRolesCommand();
            var result = await _userService.TriggerAddUserRolesAsync(cmd);

            return Ok(result);
        }

        /// <summary>
        /// Trigger clone endorser location to resumption authority
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("v1/User/TriggerAddResumptionAuthorityFromEndorser")]
        [SwaggerOperation("TriggerAddResumptionAuthorityFromEndorser")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> TriggerAddResumptionAuthorityFromEndorser()
        {
            //var cmd = new TriggerAddResumptionAuthorityFromEndorserCommand();
            //var result = await _userService.TriggerAddResumptionAuthorityFromEndorserAsync(cmd);

            //return Ok(result);
            return NotFound();
        }

        /// <summary>
        /// Update User Last Login Enterprise
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("v1/User/UpdateLastLoginEnterprise")]
        [SwaggerOperation("TriggerAddResumptionAuthorityFromEndorser")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> UpdateLastLoginEnterprise([FromBody] CreateUpdateUserViewModel model)
        {
            if (model == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var cmd = new UpdateLastLoginEnterpriseCommand
            {
                LastLoginEnterpriseId = model.LastLoginEnterpriseId
            };
            var isSuccess = await _userService.UpdateLastLoginEnterpriseAsycn(cmd);
            if (!isSuccess)
            {
                return BadRequest("Username Already In System!");
            }
            return Ok(isSuccess);
        }

        /// <summary>
        /// Update User Last Login Enterprise
        /// </summary>
        /// <returns></returns>
        [Authorize]
        [HttpPost]
        [Route("v1/User/reset-password")]
        [SwaggerOperation("Reset Password")]
        [SwaggerResponse(200, type: typeof(IdentityResult))]
        public async Task<IHttpActionResult> ResetPasswordAsync([FromBody] UserResetPasswordCommand model)
        {
            if (model == null)
            {
                return BadRequest("Unable to parse body, please ensure the format is correct.");
            }

            var result = await _userService.ResetPasswordAsync(model);

            return Ok(result);
        }

        /// <summary>
        /// Check Show feedback base on project and User
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        [Route("v1/User/CheckShowFiveStarByUser")]
        [SwaggerOperation("CheckShowFiveStarByUser")]
        [SwaggerResponse(200, type: typeof(bool))]
        public async Task<IHttpActionResult> CheckShowFiveStarByUser([FromUri] CheckShowFiveStarByUserCommand request)
        {
            var result = await _userService.CheckShowFiveStarByUser(request);

            return Ok(result);
        }
        [Authorize]
        [HttpGet]
        [Route("v1/User/ldapuser")]
        public IHttpActionResult ldapuser(string username, string password, string email, string type, string host, string port)
        {
            try
            {
                ServicePointManager.SecurityProtocol =
                SecurityProtocolType.Tls12 |
                SecurityProtocolType.Tls11 |
                SecurityProtocolType.Tls;


                try
                {
                    using (var tcp = new TcpClient())
                    {
                        tcp.Connect(host, Convert.ToInt32(port));
                    }
                }
                catch (Exception ex)
                {
                    return Ok(new
                    {
                        Tcp = ex.ToString() + "LdapConnection Test"
                    });
                }

                string ldapServer = host;
                int ldapPort = Convert.ToInt32(port);

                string baseDn = "DC=pmaoffshore,DC=com";

                var identifier = new LdapDirectoryIdentifier(ldapServer, ldapPort);

                using (var connection = new LdapConnection(identifier))
                {
                    connection.SessionOptions.ProtocolVersion = 3;
                    connection.SessionOptions.SecureSocketLayer = true;

                    connection.SessionOptions.VerifyServerCertificate +=
                        (conn, cert) => true;
                    if (type == "Basic")
                    {
                        connection.AuthType = AuthType.Basic;
                        connection.Credential = new NetworkCredential(username, password);
                    }

                    if (type == "Anonymous")
                    {
                        connection.AuthType = AuthType.Anonymous;
                        connection.Credential = new NetworkCredential(username, password);
                    }

                    if (type == "Kerberos")
                    {
                        connection.AuthType = AuthType.Kerberos;
                        connection.Credential = new NetworkCredential(username, password);
                    }
                    if (type == "Negotiate1")
                    {
                        connection.AuthType = AuthType.Negotiate;
                        connection.Credential = new NetworkCredential(username, password, "PMAOFFSHORE");
                    }
                    if (type == "Negotiate2")
                    {
                        connection.AuthType = AuthType.Negotiate;
                        connection.Credential = new NetworkCredential(username, password);
                    }

                    connection.Bind();

                    var request = new SearchRequest(
                        baseDn,
                        $"(mail={email})",
                        System.DirectoryServices.Protocols.SearchScope.Subtree,
                        new[]
                        {
                    "cn",
                    "displayName",
                    "mail",
                    "userPrincipalName",
                    "sAMAccountName",
                    "givenName",
                    "sn",
                    "department",
                    "title"
                        });

                    var response = (SearchResponse)connection.SendRequest(request);

                    if (response.Entries.Count == 0)
                    {
                        return Ok(new
                        {
                            Success = false,
                            Message = "User not found."
                        });
                    }

                    var entry = response.Entries[0];

                    string GetValue(string attributeName)
                    {
                        return entry.Attributes.Contains(attributeName)
                            ? entry.Attributes[attributeName][0]?.ToString()
                            : null;
                    }

                    return Ok(new
                    {
                        Success = true,
                        DistinguishedName = entry.DistinguishedName,
                        CommonName = GetValue("cn"),
                        DisplayName = GetValue("displayName"),
                        Email = GetValue("mail"),
                        UserPrincipalName = GetValue("userPrincipalName"),
                        SamAccountName = GetValue("sAMAccountName"),
                        GivenName = GetValue("givenName"),
                        Surname = GetValue("sn"),
                        Department = GetValue("department"),
                        Title = GetValue("title")
                    });
                }
            }
            catch (LdapException ex)
            {
                return Ok(new
                {
                    ex.Message,
                    ex.ErrorCode,
                    ex.ServerErrorMessage,
                    Inner = ex.InnerException?.Message,
                    ex.StackTrace
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    ex.Message,
                    Inner = ex.InnerException?.Message,
                    ex.StackTrace
                });
            }

        }

        [Authorize]
        [HttpGet]
        [Route("v1/User/Search")]
        public IHttpActionResult Search(string email)
        {
            var defaultSourceOfUserSearch = ConfigurationManager.AppSettings.Get(Constant.Configuration.DefaultSourceOfUserSearch);
            var credentialInfo = GlobalStaticCache.ListCredentialSources
                .FirstOrDefault(m => m.DomainName.Equals(defaultSourceOfUserSearch, StringComparison.CurrentCultureIgnoreCase));
            try
            {
                var request = new SearchUserCommand
                {
                    Keyword = email,
                    PageNumber = 1,
                    PageSize = 1,
                };

                var adHelper = new NewADHelper();

                var result = adHelper.Search(request.Keyword, 20, true, credentialInfo.ConnectionString,
                    credentialInfo.UserName, credentialInfo.Password, request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + defaultSourceOfUserSearch + "  " + credentialInfo);
            }
        }
        [Authorize]
        [HttpGet]
        [Route("v1/User/SearchExactAd")]
        public IHttpActionResult SearchExactAd(string email)
        {
            var defaultSourceOfUserSearch = ConfigurationManager.AppSettings.Get(Constant.Configuration.DefaultSourceOfUserSearch);
            var credentialInfo = GlobalStaticCache.ListCredentialSources
                .FirstOrDefault(m => m.DomainName.Equals(defaultSourceOfUserSearch, StringComparison.CurrentCultureIgnoreCase));
            try
            {
                var request = new SearchUserCommand
                {
                    Keyword = email,
                    PageNumber = 1,
                    PageSize = 1,
                };

                var adHelper = new NewADHelper();

                var adUserInfo = adHelper.SearchExactAd(request.Keyword, credentialInfo.ConnectionString, credentialInfo.UserName, credentialInfo.Password, true);
                return Ok(adUserInfo);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + defaultSourceOfUserSearch + "  " + credentialInfo);
            }
        }
        [Authorize]
        [HttpGet]
        [Route("v1/User/SearchAdUsers")]
        public IHttpActionResult SearchAdUsers(string email)
        {
            var defaultSourceOfUserSearch = ConfigurationManager.AppSettings.Get(Constant.Configuration.DefaultSourceOfUserSearch);
            var credentialInfo = GlobalStaticCache.ListCredentialSources
                .FirstOrDefault(m => m.DomainName.Equals(defaultSourceOfUserSearch, StringComparison.CurrentCultureIgnoreCase));
            try
            {
                var request = new SearchUserCommand
                {
                    Keyword = email,
                    PageNumber = 1,
                    PageSize = 1,
                };
               
                var adHelper = new NewADHelper();
                List<string> emails = new List<string>();
                emails.Add(email);
                var adUsernameToAdUser = adHelper.SearchAdUsers(null, emails, credentialInfo.ConnectionString, credentialInfo.UserName, credentialInfo.Password,false)
                    .ToDictionary(adUser => adUser.UserName, adUser => adUser);
                return Ok(adUsernameToAdUser);
            }
            catch (Exception ex)
            {
                return Ok(ex.Message + " "+ credentialInfo);
            }
        }
    }
}
