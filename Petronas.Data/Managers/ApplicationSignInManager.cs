using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Newtonsoft.Json;
using Petronas.Core.Common;
using Petronas.Core.Model;
using Petronas.Model.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;

namespace Petronas.Data.Managers
{
    public class ApplicationSignInManager : SignInManager<ApplicationUser, Guid>, IApplicationSignInManager
    {
        public ApplicationSignInManager(PetronasUserManager userManager, IAuthenticationManager authenticationManager) : base(userManager, authenticationManager)
        {

        }

        public bool IsAuthenticated => AuthenticationManager.User.Identity.IsAuthenticated;

        private UserInformationClaimModel _currentUser;
        public UserInformationClaimModel CurrentUser
        {
            get
            {
                if (_currentUser != null) return _currentUser;
                var userInformation = AuthenticationManager.User.Claims
                    .Where(m => m.Type == Constant.UserClaimType.UserInformation)
                    .Select(m => m.Value)
                    .FirstOrDefault();

                if (string.IsNullOrEmpty(userInformation)) return null;

                _currentUser = JsonConvert.DeserializeObject<UserInformationClaimModel>(userInformation);

                return _currentUser;
            }
        }

        public Guid CurrentUserId
        {
            get
            {
                var userId = AuthenticationManager.User.Claims
                    .Where(m => m.Type == ClaimTypes.NameIdentifier)
                    .Select(m => m.Value)
                    .FirstOrDefault();
                if (string.IsNullOrEmpty(userId)) return Guid.Empty;

                return Guid.Parse(userId);
            }
        }

        public string CurrentUserName
        {
            get { return AuthenticationManager.User.Identity.Name; }
        }

        private List<Guid> _listSelectedOpuIds;
        public List<Guid> ListSelectedOpuIds
        {
            get
            {
                if (_listSelectedOpuIds == null)
                {
                    _listSelectedOpuIds = new List<Guid>();
                    if (HttpContext.Current != null && HttpContext.Current.Request.Headers != null)
                    {
                        var lstOpuIdsText = HttpContext.Current.Request.Headers[Constant.Authentication.ListSelectedOpuIds];
                        if (!string.IsNullOrEmpty(lstOpuIdsText))
                        {
                            var lstOpuIds = lstOpuIdsText.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
                            if (lstOpuIds.Length > 0)
                            {
                                foreach (var opuId in lstOpuIds)
                                {
                                    try
                                    {
                                        _listSelectedOpuIds.Add(new Guid(opuId));
                                    }
                                    catch
                                    {
                                        continue;
                                    }
                                }
                            }
                        }
                    }
                }

                return _listSelectedOpuIds;
            }
        }

        private RootLocationModel _currentLocation;
        public RootLocationModel CurrentLocation
        {
            get
            {
                if (_currentLocation == null)
                {
                    if (HttpContext.Current != null)
                    {
                        try
                        {
                            var currentLocationText = HttpContext.Current.Request.Headers[Constant.Authentication.CurrentLocation];
                            _currentLocation = JsonConvert.DeserializeObject<RootLocationModel>(currentLocationText);
                        }
                        catch
                        {
                            //_currentLocation = new RootLocationModel();
                        }
                    }
                }

                return _currentLocation;
            }
        }

        private List<LocationModel> _childLocations;
        public List<LocationModel> ChildLocations
        {
            get
            {
                if (_childLocations == null)
                {
                    _childLocations = new List<LocationModel>();
                    if (this.CurrentLocation != null)
                    {
                        _childLocations = this.CurrentLocation.ChildLocations;
                    }
                }

                return _childLocations;
            }
        }

        private List<Guid> _locationLeafIds;
        public List<Guid> LocationLeafIds
        {
            get
            {
                if (_locationLeafIds == null)
                {
                    _locationLeafIds = new List<Guid>();
                    if (this.ChildLocations.Any())
                    {
                        foreach (var location in this.ChildLocations)
                        {
                            _locationLeafIds.Add(location.Id);
                            _locationLeafIds.AddRange(location.LeafLocationIds);
                        }
                    }
                }

                return _locationLeafIds;
            }
        }

        private bool? _isMisc;
        public bool IsMisc
        {
            get
            {
                if (_isMisc == null)
                {
                    _isMisc = false;
                    if (HttpContext.Current != null)
                    {
                        try
                        {
                            var isMiscText = HttpContext.Current.Request.Headers[Constant.Authentication.IsMisc];
                            _isMisc = Convert.ToBoolean(isMiscText);
                        }
                        catch { }
                    }
                }

                return _isMisc.Value;
            }
        }
    }
}
