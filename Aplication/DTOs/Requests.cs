using System.Collections.Generic;

namespace Application.DTOs
{
    // DTO para enviar un mensaje de texto simple
    public sealed record SendTextRequest(string To, string Message);

    // DTO para enviar un mensaje usando plantilla
    public sealed record SendTemplateRequest(string To, string Template, List<string> Parameters);
}
