using Microsoft.OpenApi.Models;
using OrderService.Api.Swagger;

namespace OrderService.Api.Extensions;

/// <summary>
/// Extensões para configurar o Swagger na aplicação.
/// </summary>
public static class SwaggerExtensions
{
  public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
  {
    services.AddSwaggerGen(options =>
    {
      options.CustomSchemaIds(type => type.FullName);
      options.OperationFilter<IdempotencyHeaderOperationFilter>();

      // Adiciona suporte para autorização no Swagger
      // options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
      // {
      //   In = ParameterLocation.Header,
      //   Description = "Por favor, insira 'Bearer ' seguido do seu token",
      //   Name = "Authorization",
      //   Type = SecuritySchemeType.ApiKey,
      //   Scheme = "Bearer"
      // });
      // options.AddSecurityRequirement(new OpenApiSecurityRequirement {
      //       {
      //           new OpenApiSecurityScheme
      //           {
      //               Reference = new OpenApiReference
      //               {
      //                   Type = ReferenceType.SecurityScheme,
      //                   Id = "Bearer"
      //               }
      //           },
      //           Array.Empty<string>()
      //       }});
    });

    return services;
  }
}