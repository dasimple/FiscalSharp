using Dixatrix.Fiscal.Actions;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Dixatrix.Fiscal
{
    public class FiscalClient : IDisposable
    {
        private RestClient restClient;
        private string authenticationUsername;
        private string authenticationPassword;
        private string authenticationClientId;
        private string authenticationNotes;
        private string token;

        static FiscalClient()
        {
            System.Net.ServicePointManager.SecurityProtocol =
                System.Net.SecurityProtocolType.Tls |
                System.Net.SecurityProtocolType.Tls11 |
                System.Net.SecurityProtocolType.Tls12/* |
                System.Net.SecurityProtocolType.Tls13*/;
        }

        public FiscalClient() { }

        public void Connect(string url, string httpUsername = "", string httpPassword = "", int timeout = 60) {
            if (url.EndsWith("/"))
            {
                url = url.Substring(0, url.Length - 1);
            }
            var clientOptions = new RestClientOptions(url)
            {
                Timeout = TimeSpan.FromSeconds(timeout)
            };
            if (!string.IsNullOrEmpty(httpUsername) && !string.IsNullOrEmpty(httpPassword))
            {
                clientOptions.Authenticator = new HttpBasicAuthenticator(httpUsername, httpPassword);
            }
            restClient = new RestClient(clientOptions);
        }

        public void Authenticate(string username, string password, string clientId, string notes = "")
        {
            authenticationUsername = username;
            authenticationPassword = password;
            authenticationClientId = clientId;
            authenticationNotes = notes;
            token = null;
        }

        /*public void SendDeviceInfo()
        {

        }*/

        public string ExecuteAsJson(string action)
        {
            return PrintAsJson(() => CallWithToken<object>(action));
        }

        public string ExecuteAsJson(string action, string json)
        {
            var payload = JsonSerializer.Deserialize<object>(json);
            return PrintAsJson(() => CallWithToken<object, object>(action, payload));
        }

        public void Dispose()
        {
            restClient?.Dispose();
            GC.SuppressFinalize(this);
        }

        protected D Call<P, D>(string action, P payload)
        {
            var request = new FiscalRequest<P>()
            {
                Action = action,
                Payload = payload
            };
            var restRequest = new RestRequest("/hs/forrequest/postrequest/").AddJsonBody(request);
            var restResponse = restClient.ExecutePost<FiscalResponse<D>>(restRequest);
            if (restResponse.IsSuccessful)
            {
                // https://github.com/restsharp/RestSharp/blob/dev/src/RestSharp/Response/RestResponseBase.cs#L144
                var response = restResponse.Data;
                if (response.Code == "99")
                {
                    return response.Data;
                }
                throw new FiscalException(response.Code, response.Message);
            }
            if (restResponse.StatusCode == 0)
            {
                throw new Exception(restResponse.ErrorMessage);
            }
            if (restResponse.StatusCode == System.Net.HttpStatusCode.OK)
            {
                throw new Exception("Invalid JSON received");
            }
            throw new Exception("Received unsuccessful HTTP status code " + (int)restResponse.StatusCode);
        }

        protected void CreateSessionToken()
        {
            var result = Call<AuthenticateUser.Params, AuthenticateUser.Result>("authenticateuser", new AuthenticateUser.Params()
            {
                Username = authenticationUsername,
                Password = authenticationPassword,
                ClientId = authenticationClientId,
                OtherInfo = authenticationNotes
            });
            token = result.Token;
        }

        protected D CallWithToken<P, D>(string action, P payload)
        {
            return CallWithToken<P, D>(action, JsonSerializer.SerializeToNode(payload).AsObject());
        }

        protected D CallWithToken<D>(string action)
        {
            return CallWithToken<object, D>(action, new JsonObject());
        }

        protected string PrintAsJson<D>(Func<D> callback)
        {
            try
            {
                return JsonSerializer.Serialize(callback());
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }

        private D CallWithToken<P, D>(string action, JsonObject payload)
        {
            if (string.IsNullOrEmpty(token))
            {
                CreateSessionToken();
            }
            try
            {
                payload.Add("token", token);
                return Call<JsonNode, D>(action, payload);
            }
            catch (FiscalException e)
            {
                if (e.Message == "Is Not Find User")
                {
                    payload.Remove("token");
                    CreateSessionToken();
                    return CallWithToken<P, D>(action, payload);
                }
                else
                {
                    throw e;
                }
            }
        }
    }
}
