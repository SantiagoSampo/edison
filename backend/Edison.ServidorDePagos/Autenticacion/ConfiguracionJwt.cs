using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Edison.Comun;
using Edison.ServidorDePagos.Config;
using Microsoft.IdentityModel.Tokens;

namespace Edison.ServidorDePagos.Autenticacion;

public sealed class ConfiguracionJwt
{
    public const string Emisor = "edison-pagos";
    public const string TipoNombre = "name";

    private readonly SymmetricSecurityKey _clave;

    private ConfiguracionJwt(string clave)
    {
        _clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave));
    }

    public static ConfiguracionJwt DesdeEntorno()
    {
        string clave = Configuracion.Leer(ClavesConfig.ClaveJwt, "clave-de-desarrollo-edison-pagos-2026!");

        if (Encoding.UTF8.GetByteCount(clave) < 32)
        {
            throw new InvalidOperationException("La clave JWT debe tener al menos 32 bytes.");
        }

        return new ConfiguracionJwt(clave);
    }

    public TokenValidationParameters ParametrosDeValidacion()
    {
        return new TokenValidationParameters
        {
            ValidIssuer = Emisor,
            ValidAudience = Emisor,
            IssuerSigningKey = _clave,
            NameClaimType = TipoNombre,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    }

    public string Emitir(string nombre, DateTime expira)
    {
        JwtSecurityToken token = new(
            issuer: Emisor,
            audience: Emisor,
            claims: new List<Claim> { new(TipoNombre, nombre) },
            expires: expira,
            signingCredentials: new SigningCredentials(_clave, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
