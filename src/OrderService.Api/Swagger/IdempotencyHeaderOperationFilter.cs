using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace OrderService.Api.Swagger;

/// <summary>
/// Um filtro do Swashbuckle para adicionar o header de idempotência (Idempotency-Key)
/// a todas as operações que não sejam GET.
/// </summary>
public class IdempotencyHeaderOperationFilter : IOperationFilter
{
  public void Apply(OpenApiOperation operation, OperationFilterContext context)
  {
    // Verificamos se a operação é um POST, PUT, ou PATCH.
    // Nesses casos, a idempotência é relevante.
    if (context.ApiDescription.HttpMethod?.Equals("POST", StringComparison.InvariantCultureIgnoreCase) == true ||
        context.ApiDescription.HttpMethod?.Equals("PUT", StringComparison.InvariantCultureIgnoreCase) == true ||
        context.ApiDescription.HttpMethod?.Equals("PATCH", StringComparison.InvariantCultureIgnoreCase) == true)
    {
      // Adiciona o parâmetro do header à documentação da operação.
      operation.Parameters.Add(new OpenApiParameter
      {
        Name = "Idempotency-Key",
        In = ParameterLocation.Header,
        Description = "Chave única para garantir a idempotência da requisição.",
        Required = false, // Não é obrigatório, mas recomendado para operações de escrita.
        Schema = new OpenApiSchema
        {
          Type = "string",
          Format = "uuid",
          Example = new Microsoft.OpenApi.Any.OpenApiString(Guid.NewGuid().ToString())
        }
      });
    }
  }
}