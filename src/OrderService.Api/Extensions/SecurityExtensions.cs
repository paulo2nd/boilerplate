using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace OrderService.Api.Extensions;

/// <summary>
/// Extensões para configurar serviços de segurança na aplicação.
/// </summary>
public static class SecurityExtensions
{
  public static IServiceCollection AddSecurityServices(this IServiceCollection services, IConfiguration configuration)
  {
    // Comentei para podermos focar em outras coisas, mas aqui é o lugar certo para a configuração.
    /*
    services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        // Em um projeto real, estes valores viriam do appsettings.json
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "YourIssuer",
            ValidAudience = "YourAudience",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("YourSuperSecretKeyForAuthenticationOfAtLeast32Characters"))
        };
    });
    */

    // services.AddAuthorization();

    return services;
  }
}