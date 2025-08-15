using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Abstractions
{
    public interface IWhatsAppClient
    {
        Task<SendMessageResult> SendTextAsync(string toE164, string body, CancellationToken ct = default);
        Task<SendMessageResult> SendTextAsync(
            string toE164,
            string templateName,
            string langCode,
            IEnumerable<(string type, string value)>? bodyParms = null,
            CancellationToken ct = default);
    }
}
