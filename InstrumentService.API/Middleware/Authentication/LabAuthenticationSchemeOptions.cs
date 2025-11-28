using Microsoft.AspNetCore.Authentication;
namespace InstrumentService.API.Middleware.Authentication
{
    public class LabAuthenticationSchemeOptions : AuthenticationSchemeOptions
    {
        public string IssuerSigningKey { get; set; } = default!;

        public string ValidIssuer { get; set; } = default!;

        public string ValidAudience { get; set; } = default!;
    }
}
