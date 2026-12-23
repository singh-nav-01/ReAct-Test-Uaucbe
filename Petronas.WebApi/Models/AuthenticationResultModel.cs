using Newtonsoft.Json;

namespace Petronas.WebApi.Models
{
    ///<Summary>
    /// 
    ///</Summary>
    public class AuthenticationResultModel
    {
        #region Properties
        ///<Summary>
        /// 
        ///</Summary>
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }
        ///<Summary>
        /// 
        ///</Summary>
        [JsonProperty("token_type")]
        public string Type { get; set; }
        ///<Summary>
        /// 
        ///</Summary>
        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }
        ///<Summary>
        /// 
        ///</Summary>
        [JsonProperty("scope")]
        public string Scope { get; set; }
        ///<Summary>
        /// 
        ///</Summary>
        [JsonProperty("id_token")]
        public string IdToken { get; set; }

        #endregion
    }
}