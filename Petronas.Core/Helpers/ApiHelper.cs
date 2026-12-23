using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Core.Helpers
{
    public static class ApiHelper
    {
        public static HttpResponseMessage Get(string url)
        {
            //init http client
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            if (url.Contains("Orga"))
            {
                client.Timeout = new TimeSpan(0, 100, 0);
            }

            //call web api
            HttpResponseMessage response = client.GetAsync(url).Result;

            return response;
        }

        public static HttpResponseMessage Post(string url, string parameters)
        {
            //init http client
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var content = new StringContent(parameters, Encoding.UTF8, "application/json");

            //call web api
            HttpResponseMessage response = client.PostAsync(url, content).Result;

            return response;
        }

        public static async Task<HttpResponseMessage> PostAsync(string url, string parameters)
        {
            //init http client
            var client = new HttpClient()
            {
                Timeout = TimeSpan.FromMinutes(3)
            };
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var content = new StringContent(parameters, Encoding.UTF8, "application/json");

            //call web api
            HttpResponseMessage response = await client.PostAsync(url, content);

            return response;
        }

        public static HttpResponseMessage Post(string url, object data)
        {
            var parameters = JsonConvert.SerializeObject(data);

            return Post(url, parameters);
        }

        public static async Task<object> PostFormUrlEncoded(string url, Dictionary<string, string> postData)
        {
            using (var httpClient = new HttpClient())
            {
                using (var content = new FormUrlEncodedContent(postData))
                {
                    content.Headers.Clear();
                    content.Headers.Add("Content-Type", "application/x-www-form-urlencoded");

                    HttpResponseMessage response = await httpClient.PostAsync(url, content);

                    var result = await response.Content.ReadAsStringAsync();
                    var deserialized = JsonConvert.DeserializeObject<object>(result);

                    return deserialized;
                }
            }
        }

        public static async Task<object> PostFormUrlEncoded(string url, object data)
        {
            var parameters = JsonConvert.SerializeObject(data);

            var dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(parameters);

            return await PostFormUrlEncoded(url, dictionary);
        }

    }
}