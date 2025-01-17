using Dixatrix.Fiscal.Actions;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Dixatrix.Fiscal
{
    public partial class FiscalClient : IDisposable
    {
        private RestClient restClient;
        private string token;

        public FiscalClient() { }

        public void Connect(string url, string httpUsername = "", string httpPassword = "") {
            if (url.EndsWith("/"))
            {
                url = url.Substring(0, url.Length - 1);
            }
            var clientOptions = new RestClientOptions(url);
            if (!string.IsNullOrEmpty(httpUsername) && !string.IsNullOrEmpty(httpPassword))
            {
                clientOptions.Authenticator = new HttpBasicAuthenticator(httpUsername, httpPassword);
            }
            restClient = new RestClient(clientOptions);
        }

        public void Authenticate(string username, string password, string clientId, string notes = "")
        {
            var payload = new AuthenticateUser.Params()
            {
                Username = username,
                Password = password,
                ClientId = clientId,
                OtherInfo = notes
            };
            var result = Call<AuthenticateUser.Params, AuthenticateUser.Result>("authenticateuser", payload);
            token = result.Token;
        }

        /*public void SendDeviceInfo()
        {

        }*/

        public string DirectAsJson<P, D>(string action, string json)
        {
            var payload = JsonSerializer.Deserialize<P>(json);
            return JsonSerializer.Serialize(CallWithToken<P, D>(action, payload));
        }

        public string DirectAsJson<D>(string action)
        {
            return JsonSerializer.Serialize(CallWithToken<D>(action));
        }

        public void Dispose()
        {
            restClient?.Dispose();
            GC.SuppressFinalize(this);
        }

        protected D Call<P, D>(string action, P payload)
        {
            var request = new Request<P>()
            {
                Action = action,
                Payload = payload
            };
            var response = restClient.PostJson<Request<P>, Response<D>>("/hs/forrequest/postrequest/", request);
            if (response.Code != "99")
            {
                throw new Exception(); // TODO
            }
            return response.Data;
        }

        protected D CallWithToken<P, D>(string action, P payload)
        {
            var payloadWithToken = JsonSerializer.SerializeToNode(payload);
            payloadWithToken.AsObject().Add("token", token);
            // var payloadWithToken = payloadWithoutToken.Deserialize();
            // try { ... 
            var result = Call<JsonNode, D>(action, payloadWithToken);
            return result;
        }

        protected D CallWithToken<D>(string action)
        {
            var payload = new JsonObject(new List<KeyValuePair<string, JsonNode>>()
            {
                new KeyValuePair<string, JsonNode>("token", JsonValue.Create(token))
            });
            // try { ... 
            var result = Call<JsonObject, D>(action, payload);
            return result;
        }
    }
}
