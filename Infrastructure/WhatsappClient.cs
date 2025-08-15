using Aplication.Abstractions;
using Aplication.Options;
using Domain.Entities;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrastructure
{
    public sealed class WhatsappClient : IWhatsAppClient
    {
        private readonly IHttpClientFactory _httpClient;
        private readonly WhatsappOptions _options;

        public WhatsappClient(IHttpClientFactory httpClientFactory, IOptions<WhatsappOptions> opt)
        {
            (_httpClient, _options) = (httpClientFactory, opt.Value);
        }

        public async Task<SendMessageResult> SendTemplateAsync(string toE164, string templateName, string langCode, IEnumerable<(string type, string value)>? bodyParms = null, CancellationToken ct = default)
        {
            var client = _httpClient.CreateClient("whatsapp");
            var endpoint = $"{_options.PhoneNumberId}/messages";

            object? components = null;

            if (bodyParms != null) {

                components = new[]
                {
                    new
                    {
                        type = "body",
                        parameters = bodyParms.Select(p => new {type = p.type, text = p.value})
                    }
                };
            }

            var payload = new
            {
                messaging_product = "whatsapp",
                to = toE164,
                type = "template",
                template = new
                {
                    name = templateName,
                    language = new { code = langCode },
                    components = components
                }
            };

            using var res = await client.PostAsJsonAsync(endpoint, payload, ct);
            var json  = await res.Content.ReadAsStringAsync(ct);

            if (!res.IsSuccessStatusCode) return new(null, false, json);

            using var doc = JsonDocument.Parse(json);
            var id = doc.RootElement.GetProperty("messages")[0].GetProperty("id").GetString()!;

            return new(id, true, null);
        }

        public Task<SendMessageResult> SendTextAsync(string toE164, string body, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
