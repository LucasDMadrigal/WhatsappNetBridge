using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public sealed record SendMessageResult(string MessageId, bool Success, string? Error);

}
