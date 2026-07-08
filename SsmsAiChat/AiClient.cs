using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace SsmsAiChat
{
    public sealed class AiClient
    {
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };

        public async Task<string> SendAsync(AiChatOptionsPage options, IList<ChatMessage> messages)
        {
            if (string.IsNullOrWhiteSpace(options.EndpointUrl)) throw new InvalidOperationException("Endpoint URL fehlt.");
            if (string.IsNullOrWhiteSpace(options.Model)) throw new InvalidOperationException("Model fehlt.");

            var payload = new
            {
                model = options.Model,
                messages = messages.Select(m => new { role = m.Role, content = m.Content }).ToArray(),
                temperature = 0.2
            };

            using (var req = new HttpRequestMessage(HttpMethod.Post, options.EndpointUrl))
            {
                req.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                if (!string.IsNullOrWhiteSpace(options.ApiKey)) req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);

                using (var res = await Http.SendAsync(req).ConfigureAwait(false))
                {
                    var json = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (!res.IsSuccessStatusCode) return $"HTTP {(int)res.StatusCode}: {res.ReasonPhrase}\n\n{json}";
                    var parsed = JObject.Parse(json);
                    return parsed["choices"]?[0]?["message"]?["content"]?.ToString() ?? json;
                }
            }
        }
    }

    public sealed class ChatMessage
    {
        public string Role { get; set; }
        public string Content { get; set; }
        public ChatMessage(string role, string content) { Role = role; Content = content; }
    }
}
