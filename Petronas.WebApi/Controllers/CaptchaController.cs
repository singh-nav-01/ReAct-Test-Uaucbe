using Newtonsoft.Json;
using Petronas.WebApi.Helper;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Petronas.WebApi.Controllers
{
    [AllowAnonymous]
    [RoutePrefix("v1/captcha")]
    public class CaptchaController : BaseController
    {
        private const string SecretKey = "__REPLACE_ME__"; // store securely (e.g., Azure Key Vault)
        private const int ExpiryMinutes = 3;
        private readonly RedisHelper _redis = new RedisHelper("UAUC_Captcha_");

        public CaptchaController()
        {
        }

        [HttpGet]
        [Route("getCaptcha")]
        public HttpResponseMessage GetCaptcha()
        {
            string answer = GenerateRandomText(5);
            //long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            long timestamp = (long)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc))).TotalSeconds;

            string payload = JsonConvert.SerializeObject(new { answer, timestamp });
            string token = CreateHmacToken(payload);

            using (Bitmap image = CreateCaptchaImage(answer))
            using (var ms = new MemoryStream())
            {
                image.Save(ms, ImageFormat.Png);
                var imageBytes = ms.ToArray();

                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    image = $"data:image/png;base64,{Convert.ToBase64String(imageBytes)}",
                    token
                });
            }
        }

        [HttpPost]
        [Route("verify")]
        public async Task<IHttpActionResult> VerifyCaptcha([FromBody] CaptchaVerification model)
        {
            if (!ValidateHmacToken(model.Token, out string payload)) return BadRequest("Invalid token.");

            var data = JsonConvert.DeserializeObject<dynamic>(payload);
            string expected = data.answer;
            long timestamp = data.timestamp;

            //long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            long now = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
            if (now - timestamp > ExpiryMinutes * 60)
                return BadRequest("CAPTCHA expired.");

            var isValid = string.Equals(expected.ToString(), model.Input?.Trim(), StringComparison.OrdinalIgnoreCase);
            if (isValid)
            {
                var captchaId = Guid.NewGuid().ToString().ToLower();
                _redis.AddData(captchaId, expected.ToString());
                return Ok(new {isSuccess = true, captchaId, captchaValue = expected.ToString() });
            }

            return Ok(new { isSuccess = false });
        }

        private string CreateHmacToken(string payload)
        {
            var bytes = Encoding.UTF8.GetBytes(payload);
            var key = Encoding.UTF8.GetBytes(SecretKey);
            using (var hmac = new HMACSHA256(key))
            {
                var hash = hmac.ComputeHash(bytes);
                var hashBase64 = Convert.ToBase64String(hash);
                return Convert.ToBase64String(Encoding.UTF8.GetBytes(payload)) + "." + hashBase64;
            }
        }

        private bool ValidateHmacToken(string token, out string payload)
        {
            payload = null;
            try
            {
                var parts = token.Split('.');
                if (parts.Length != 2) return false;

                var payloadBytes = Convert.FromBase64String(parts[0]);
                payload = Encoding.UTF8.GetString(payloadBytes);

                var expectedHash = parts[1];
                var key = Encoding.UTF8.GetBytes(SecretKey);

                using (var hmac = new HMACSHA256(key))
                {
                    var actualHash = hmac.ComputeHash(payloadBytes);
                    var actualHashBase64 = Convert.ToBase64String(actualHash);
                    return actualHashBase64 == expectedHash;
                }
            }
            catch
            {
                return false;
            }
        }

        private string GenerateRandomText(int length)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var rnd = new Random();
            return new string(Enumerable.Range(0, length).Select(_ => chars[rnd.Next(chars.Length)]).ToArray());
        }

        private Bitmap CreateCaptchaImage(string text)
        {
            int width = 180;
            int height = 80;
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                Random rand = new Random();

                // Add background noise - random lines
                for (int i = 0; i < 8; i++)
                {
                    int x1 = rand.Next(width);
                    int y1 = rand.Next(height);
                    int x2 = rand.Next(width);
                    int y2 = rand.Next(height);
                    g.DrawLine(new Pen(Color.Gray, 1), x1, y1, x2, y2);
                }

                // Set up fonts and format
                var fonts = new[] { "Arial", "Verdana", "Times New Roman", "Tahoma" };
                var fontName = fonts[rand.Next(fonts.Length)];
                Font font = new Font(fontName, 26, FontStyle.Bold);

                // Add each character with slight rotation
                for (int i = 0; i < text.Length; i++)
                {
                    float angle = rand.Next(-25, 25);
                    g.TranslateTransform(30 * i + 10, 25); // Move origin
                    g.RotateTransform(angle);

                    g.DrawString(text[i].ToString(), font, Brushes.Black, 0, 0);

                    g.RotateTransform(-angle); // Reset rotation
                    g.TranslateTransform(-30 * i - 10, -25); // Reset origin
                }

                // Add random pixel noise
                for (int i = 0; i < 150; i++)
                {
                    int x = rand.Next(width);
                    int y = rand.Next(height);
                    bmp.SetPixel(x, y, Color.Gray);
                }
            }

            return bmp;
        }

        public class CaptchaVerification
        {
            public string Input { get; set; }
            public string Token { get; set; }
        }
    }
}