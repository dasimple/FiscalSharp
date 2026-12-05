using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Dixatrix.Fiscal
{
    public class FiscalClient : IDisposable
    {
        #region Constants
        public const string NotFoundUserError = "Is Not Find User";
        public const string NoAccessError = "Is Not User Acces";
        #endregion

        private RestClient restClient;
        private string authenticationUsername;
        private string authenticationPassword;
        private string authenticationClientId;
        private string authenticationNotes;
        private int authenticationRetries = 1;
        private JsonElement session;
        private string sessionToken;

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

        public void Authenticate(string username, string password, string clientId, string notes = "", int retries = 1)
        {
            authenticationUsername = username;
            authenticationPassword = password;
            authenticationClientId = clientId;
            authenticationNotes = notes;
            authenticationRetries = Math.Max(1, retries);
            ResetSession();
        }

        public void ResetSession()
        {
            session = new JsonElement();
            sessionToken = null;
        }

        public JsonElement GetSession(bool recreate = false)
        {
            if (recreate || string.IsNullOrEmpty(sessionToken))
            {
                CreateSessionToken();
            }
            return session;
        }

        public string GetSessionAsJson(bool recreate = false)
        {
            return PrintAsJson(() => GetSession(recreate));
        }

        public JsonElement Execute(string action)
        {
            return CallWithToken(action);
        }

        public string ExecuteAsJson(string action)
        {
            return PrintAsJson(() => Execute(action));
        }

        public JsonElement ExecuteWith(string action, JsonObject payload)
        {
            return CallWithToken(action, payload);
        }

        public string ExecuteWithAsJson(string action, string json)
        {
            var payload = JsonSerializer.Deserialize<JsonObject>(json);
            return PrintAsJson(() => ExecuteWith(action, payload));
        }

        public void Dispose()
        {
            restClient?.Dispose();
            GC.SuppressFinalize(this);
        }

        protected JsonElement Call(string action, JsonObject payload)
        {
            var request = new JsonObject
            {
                { "url", action },
                { "data_url", payload }
            };
            var restRequest = new RestRequest("/hs/forrequest/postrequest/").AddJsonBody(request);
            var restResponse = restClient.ExecutePost<JsonDocument>(restRequest);
            if (restResponse.IsSuccessful)
            {
                // https://github.com/restsharp/RestSharp/blob/dev/src/RestSharp/Response/RestResponseBase.cs#L144
                var responseJson = restResponse.Data;
                var response = responseJson.RootElement;
                var responseCode = response.GetProperty("return").GetString();
                if (responseCode == "99")
                {
                    return response.GetProperty("data");
                }
                var responseMessage = response.GetProperty("message").GetString();
                throw new FiscalException(responseCode, responseMessage);
            }
            if (restResponse.StatusCode == 0)
            {
                throw new Exception(restResponse.ErrorMessage);
            }
            if (restResponse.StatusCode == System.Net.HttpStatusCode.OK)
            {
                throw new Exception("Invalid JSON received");
            }
            if (restResponse.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                throw new Exception("Server error: " + restResponse.Content);
            }
            throw new Exception("Received unsuccessful HTTP status code " + (int)restResponse.StatusCode);
        }

        protected void CreateSessionToken()
        {
            var payload = new JsonObject
            {
                { "username", authenticationUsername },
                { "password", authenticationPassword },
                { "clientid", authenticationClientId },
                { "otherinfo", authenticationNotes }
            };
            session = Call("authenticateuser", payload);
            sessionToken = session.GetProperty("token").GetString();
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

        protected JsonElement CallWithToken(string action, JsonObject payload = null, int? retries = null)
        {
            if (retries == null)
            {
                retries = authenticationRetries;
            }
            if (string.IsNullOrEmpty(sessionToken))
            {
                CreateSessionToken();
            }
            try
            {
                if (payload == null)
                {
                    payload = new JsonObject();
                }

                // Make sure someone by accident added this property
                if (payload.ContainsKey("token"))
                {
                    payload.Remove("token");
                }
                payload.Add("token", sessionToken);

                return Call(action, payload);
            }
            catch (FiscalException e)
            {
                if (e.Message == NotFoundUserError && retries > 0)
                {
                    payload.Remove("token");
                    CreateSessionToken();
                    var cleanedPayload = payload.DeepClone().AsObject();
                    return CallWithToken(action, cleanedPayload, retries - 1);
                }
                else
                {
                    throw e;
                }
            }
        }
    }
}
