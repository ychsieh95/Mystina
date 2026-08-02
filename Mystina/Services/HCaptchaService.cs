using System.Net;
using Newtonsoft.Json.Linq;
using RestSharp;

namespace Mystina.Services
{
    public class HCaptchaService
    {
        public bool HCaptchaPassed(string secret, string gRecaptchaResponse, string remoteIP)
        {
            RestClient client = new RestClient("https://hcaptcha.com");

            RestRequest request = new RestRequest("siteverify", Method.Post);
            request.AddParameter("secret", secret);
            request.AddParameter("response", gRecaptchaResponse);
            request.AddParameter("remoteip", remoteIP);

            RestResponse response = client.Execute(request);
            string content = response.Content;

            if (response.StatusCode != HttpStatusCode.OK)
                return false;
            else
            {
                dynamic jsonObject = JObject.Parse(content);
                return jsonObject.success == "true";
            }
        }
    }
}
