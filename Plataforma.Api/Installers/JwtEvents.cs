using Microsoft.AspNetCore.Authentication.JwtBearer;
using Plataforma.Core.Infra.Data.Interfaces.Account;
using System.Security.Claims;

namespace Plataforma.Api.Installers
{
    public static class JwtEvents
    {
        public static async Task ValidateActiveAccount(TokenValidatedContext context)
        {
            var userIdClaim = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                context.Fail("Token inválido");
                return;
            }

            var accountRepository = context.HttpContext.RequestServices.GetRequiredService<IAccountRepository>();
            var isActive = await accountRepository.IsAccountActiveAsync(userId);

            if (!isActive)
            {
                context.Fail("Usuário inativo");
            }
        }
    }
}