using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
namespace InstrumentService.API.Middleware.Authentication
{
    public class LabAuthenticationHandler(
        IOptionsMonitor<LabAuthenticationSchemeOptions> options,
        ILoggerFactory loggerFactory,
        UrlEncoder encoder)
        : AuthenticationHandler<LabAuthenticationSchemeOptions>(options, loggerFactory, encoder)
    {

        private const string AUTH_STATUS = "AuthResultStatus";
        private readonly ILogger _logger = loggerFactory.CreateLogger<LabAuthenticationHandler>();

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            _logger.LogInformation("Handling authentication...");

            var path = Context.Request.Path.Value?.ToLower();
            if (!path!.StartsWith("/api"))
            {
                _logger.LogInformation("No authentication with passing path.");
                Context.Items[AUTH_STATUS] = "NoResult";
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            var endpoints = Context.GetEndpoint();
            var requiresAuth = endpoints?.Metadata.GetMetadata<IAuthorizeData>() != null;
            if (!requiresAuth)
            {
                Context.Items[AUTH_STATUS] = "NoResult";
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            var authorizationHeaders = Context.Request.Headers.Authorization;
            if (authorizationHeaders.Count == 0)
            {
                Context.Items[AUTH_STATUS] = "Fail";
                Context.Items["AuthResultMessage"] = "Authorization header is missing.";
                return Task.FromResult(AuthenticateResult.Fail("Authorization header is missing."));
            }

            var tokenValue = authorizationHeaders[0]?.Replace("Bearer ", "");
            if (!string.IsNullOrEmpty(tokenValue) && VerifyToken(tokenValue, out var claimsPrincipal))
            {
                var ticket = new AuthenticationTicket(claimsPrincipal!, Scheme.Name);

                return Task.FromResult(AuthenticateResult.Success(ticket));
            }

            Context.Items[AUTH_STATUS] = "Fail";
            Context.Items["AuthResultMessage"] = "Verify token unsuccessfully.";
            return Task.FromResult(AuthenticateResult.Fail("Verify token unsuccessfully."));
        }

        private bool VerifyToken(string tokenValue, out ClaimsPrincipal? claimsPrincipal)
        {
            if (!Validate(tokenValue, out claimsPrincipal))
            {
                _logger.LogError("Token validation failed.");

                return false;
            }

            return true;
        }

        private bool Validate(string tokenValue, out ClaimsPrincipal? claimsPrincipal)
        {
            var handler = new JwtSecurityTokenHandler();
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(Options.IssuerSigningKey)),
                ValidateIssuer = true,
                ValidIssuer = Options.ValidIssuer,
                ValidateAudience = true,
                ValidAudience = Options.ValidAudience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            try
            {
                claimsPrincipal = handler.ValidateToken(tokenValue, tokenValidationParameters, out _);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                claimsPrincipal = null;

                return false;
            }
        }
    }
}
