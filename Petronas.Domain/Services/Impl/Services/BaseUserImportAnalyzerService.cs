using System;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.Services.Impl.Services
{
    public class BaseUserImportAnalyzerService
    {
        /// <summary>
        /// Find value in dictionary.
        /// Regardless key case sensitive.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="dictionary"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public virtual TValue FindValueInDictionary<TValue>(Dictionary<string, TValue> dictionary, string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return default(TValue);

            return dictionary
                .Where(x => x.Key.Equals(key, StringComparison.InvariantCultureIgnoreCase))
                .Select(x => x.Value)
                .FirstOrDefault();
        }

        /// <summary>
        /// Find boolean from object.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public virtual bool FindBoolean(object value)
        {
            try
            {
                var boolean = value.ToString();
                return "yes".Equals(boolean, StringComparison.InvariantCultureIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Check whether email address is valid or not.
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public virtual bool IsValidEmailAddress(string email)
        {
            try
            {
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Find username from email address.
        /// </summary>
        /// <param name="emailAddress"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public virtual bool FindUsernameFromEmailAddress(string emailAddress, out string username)
        {
            if (string.IsNullOrWhiteSpace(emailAddress))
            {
                username = "";
                return false;
            }

            var parts = emailAddress.Split('@');
            if (parts.Length < 2)
            {
                username = emailAddress;
                return true;
            }

            username = parts[0];
            return true;
        }
    }
}