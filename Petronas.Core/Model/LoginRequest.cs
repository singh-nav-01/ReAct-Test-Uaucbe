namespace Petronas.Core.Model
{
    public class LoginRequest
    {
        public string Id { get; set; }
        public string Domain { get; set; }
        public string UserId { get; set; }
        public string Password { get; set; }
        public string ApplicationId { get; set; }
        public string AccessToken { get; set; }
        public LoginClient Client { get; set; }
    }

    public class LoginClient
    {
        public string Ip { get; set; }
        public string HostName { get; set; }
        public string UserAgent { get; set; }
    }
}