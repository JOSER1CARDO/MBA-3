using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace Tech.Api.Authetications
{
    public class AppIdentityUser : IAppIdentityUser
    {
        private readonly IHttpContextAccessor _accessor;

        public AppIdentityUser(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        public Guid ObterUsuarioId()
        {
            if (!EstaAutenticado()) return Guid.Empty;

            var claim = _accessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(claim))
                claim = _accessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            return claim is null ? Guid.Empty : Guid.Parse(claim);
        }

        public string ObterEmail()
        {
            if (!EstaAutenticado()) return string.Empty;

            var claim = _accessor.HttpContext?.User.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(claim))
                claim = _accessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Email)?.Value;

            return claim is null ? string.Empty : claim;
        }

        public bool Administrador()
        {
            if (!EstaAutenticado()) return false;

            var claim = _accessor.HttpContext?.User.FindFirst("level")?.Value;

            if (string.IsNullOrEmpty(claim))
                claim = _accessor.HttpContext?.User.FindFirst("level")?.Value;

            return claim is null ? false : string.Equals(claim, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        public bool EstaAutenticado()
        {
            return _accessor.HttpContext?.User.Identity is { IsAuthenticated: true };
        }


    }
}
