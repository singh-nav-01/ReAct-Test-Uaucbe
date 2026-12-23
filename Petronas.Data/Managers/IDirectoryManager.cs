using Petronas.Core.Common;
using System.Collections.Generic;

namespace Petronas.Data.Managers
{
    public interface IDirectoryManager
    {
        UserInfo GetUserInformation(string username);
        UserInfo GetValidUser(string username);
        UserInfo GetValidUser(string username, string password);

        /// <summary>
        /// Search user
        /// </summary>
        /// <param name="term">part of user account name or display name</param>
        /// <returns>Return list of user info has term, Maximum 100 user object</returns>
        IList<UserInfo> Search(string term);

        /// <summary>
        /// Searches the specified term.
        /// </summary>
        /// <param name="term">The term.</param>
        /// <param name="userOnly">if set to <c>true</c> [user only].</param>
        /// <returns></returns>
        IList<UserInfo> Search(string term, bool userOnly);

        /// <summary>
        /// Search user with limit return object
        /// </summary>
        /// <param name="term">part of user account name or display name</param>
        /// <param name="limit">number of object to return</param>
        /// <returns>Return list of user info has term</returns>
        IList<UserInfo> Search(string term, int limit);

        /// <summary>
        /// Searches the specified term.
        /// </summary>
        /// <param name="term">The term.</param>
        /// <param name="limit">The limit.</param>
        /// <param name="userOnly">if set to <c>true</c> [user only].</param>
        /// <returns></returns>
        IList<UserInfo> Search(string term, int limit, bool userOnly);

        /// <summary>
        /// Search unique user with exact account name on active directory.
        /// </summary>
        /// <param name="user">user account name</param>
        /// <returns>User profile object</returns>
        UserInfo SearchExact(string user);

        /// <summary>
        /// Gets user by distinguished name
        /// </summary>
        /// <param name="distinguishedName">Distinguished name.</param>
        /// <returns></returns>
        UserInfo GetByDistinguishedName(string distinguishedName);

        /// <summary>
        /// Get Account Name
        /// </summary>
        /// <param name="accountName"></param>
        /// <returns></returns>
        UserInfo GetByAccountName(string accountName);

        /// <summary>
        /// Get user by SId
        /// </summary>
        /// <param name="sid">Sid</param>
        /// <returns>user info object</returns>
        UserInfo GetBySId(string sid);

        /// <summary>
        /// Gets the user by group.
        /// </summary>
        /// <param name="groupName">Name of the group.</param>
        /// <returns></returns>
        IList<UserInfo> GetUserByGroup(string groupName);

        /// <summary>
        /// Get user by company, office, department and userName
        /// </summary>
        /// <param name="company"> </param>
        /// <param name="office"> </param>
        /// <param name="department"></param>
        /// <param name="userName"></param>
        /// <param name="limit"> </param>
        /// <returns></returns>
        IList<UserInfo> Search(string company, string office, string department, string userName, int limit);

        /// <summary>
        /// Get user by company, office and userName
        /// </summary>
        /// <param name="company"></param>
        /// <param name="office"></param>
        /// <param name="department"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        IList<UserInfo> Search(string company, string office, string department, int limit);

        bool CheckConnection(string accountName);

        UserInfo GetUserPhotoByUsername(string username);
    }
}
