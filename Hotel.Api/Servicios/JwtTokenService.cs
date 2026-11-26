using System.Globalization;
using System.Text;
using Hotel.Dominio.EntidadesTipadas;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Hotel.Api.Servicios
{
    public sealed class JwtSettings
    {
        public const string SectionName = "JwtSettings";

        public string Key { get; set; } = string.Empty;
        public string Issuer { get; set; } = "Hotel.Api";
        public string Audience { get; set; } = "Hotel.WindowsForms";
        public int ExpirationMinutes { get; set; } = 480;
    }

    public interface IJwtTokenService
    {
        (string Token, DateTime ExpiraUtc) GenerarToken(LoginResponseDTO sesion);
    }

    public sealed class JwtTokenService : IJwtTokenService
    {
        private readonly JwtSettings _settings;
        private readonly SigningCredentials _signingCredentials;
        private readonly JsonWebTokenHandler _tokenHandler = new();

        public JwtTokenService(JwtSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));

            if (string.IsNullOrWhiteSpace(_settings.Key) ||
                _settings.Key.Length < 32 ||
                Encoding.UTF8.GetByteCount(_settings.Key) < 32)
            {
                throw new InvalidOperationException(
                    "JwtSettings:Key debe tener al menos 32 caracteres/bytes para firmar tokens HS256.");
            }

            if (string.IsNullOrWhiteSpace(_settings.Issuer))
                throw new InvalidOperationException("JwtSettings:Issuer es obligatorio.");

            if (string.IsNullOrWhiteSpace(_settings.Audience))
                throw new InvalidOperationException("JwtSettings:Audience es obligatorio.");

            if (_settings.ExpirationMinutes <= 0)
                throw new InvalidOperationException("JwtSettings:ExpirationMinutes debe ser mayor que cero.");

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
            _signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        }

        public (string Token, DateTime ExpiraUtc) GenerarToken(LoginResponseDTO sesion)
        {
            ArgumentNullException.ThrowIfNull(sesion);

            DateTime ahoraUtc = DateTime.UtcNow;
            DateTime expiraUtc = ahoraUtc.AddMinutes(_settings.ExpirationMinutes);

            var claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = sesion.UsuarioId.ToString(CultureInfo.InvariantCulture),
                [JwtRegisteredClaimNames.UniqueName] = sesion.Username,
                [JwtRegisteredClaimNames.Name] = sesion.NombreCompleto,
                ["role"] = sesion.Rol,
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString("N")
            };

            if (sesion.ClienteId.HasValue && sesion.ClienteId.Value > 0)
            {
                claims["cliente_id"] = sesion.ClienteId.Value.ToString(CultureInfo.InvariantCulture);
            }

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = _settings.Issuer,
                Audience = _settings.Audience,
                IssuedAt = ahoraUtc,
                NotBefore = ahoraUtc,
                Expires = expiraUtc,
                Claims = claims,
                SigningCredentials = _signingCredentials
            };

            string token = _tokenHandler.CreateToken(descriptor);
            return (token, expiraUtc);
        }
    }
}
