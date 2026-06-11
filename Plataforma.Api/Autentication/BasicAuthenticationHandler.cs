using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Plataforma.Core.Interfaces.ApiClient;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace Plataforma.Api.Authentication
{
    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly IApiClientService _clientService;

        public BasicAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            IApiClientService clientService)
            : base(options, logger, encoder)
        {
            _clientService = clientService;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            // Verifica se existe Authorization
            if (!Request.Headers.ContainsKey("Authorization"))
                return AuthenticateResult.Fail("Credenciais não informadas.");

            try
            {
                // Obtém o header Authorization
                var authHeader = AuthenticationHeaderValue.Parse(Request.Headers["Authorization"]!);

                // Verifica se é Basic
                if (!authHeader.Scheme.Equals("Basic", StringComparison.OrdinalIgnoreCase))
                    return AuthenticateResult.Fail("Tipo de autenticação inválido.");

                // Decodifica Base64
                var credentialBytes = Convert.FromBase64String(authHeader.Parameter!);
                var credentials = Encoding.UTF8.GetString(credentialBytes);

                // Divide client:secret
                var parts = credentials.Split(':', 2);

                if (parts.Length != 2)
                    return AuthenticateResult.Fail("Credenciais inválidas.");

                var client = parts[0];
                var secret = parts[1];

                // Valida no banco/service
                var valid = await _clientService.ValidateCredentialsAsync(client, secret);

                if (!valid)
                    return AuthenticateResult.Fail("Usuário inválido.");

                // Claims do usuário autenticado
                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, client)
                };

                var identity = new ClaimsIdentity(claims, Scheme.Name);

                var principal = new ClaimsPrincipal(identity);

                var ticket = new AuthenticationTicket(principal, Scheme.Name);

                return AuthenticateResult.Success(ticket);
            }
            catch
            {
                return AuthenticateResult.Fail("Erro ao autenticar.");
            }
        }
    }
}