using Microsoft.Extensions.Caching.Distributed;
using System.Text;
using System.Text.Json;

namespace OrderService.Api.Middleware;

/// <summary>
/// Middleware para garantir idempotência em requisições HTTP.
/// </summary>
public class IdempotencyMiddleware(RequestDelegate next, IDistributedCache cache, ILogger<IdempotencyMiddleware> logger)
{
  private readonly RequestDelegate _next = next;
  private readonly IDistributedCache _cache = cache;
  private readonly ILogger<IdempotencyMiddleware> _logger = logger;
  private const string IdempotencyKeyHeader = "Idempotency-Key";

  public async Task InvokeAsync(HttpContext context)
  {
    // Aplica o middleware apenas para métodos que podem alterar o estado (ex: POST)
    if (!context.Request.Method.Equals("POST", StringComparison.OrdinalIgnoreCase))
    {
      await _next(context);
      return;
    }

    if (!context.Request.Headers.TryGetValue(IdempotencyKeyHeader, out var idempotencyKey))
    {
      // Se a chave não for fornecida, continua o processamento normal.
      await _next(context);
      return;
    }

    var cacheKey = $"idempotency:{idempotencyKey}";
    var cachedResponse = await _cache.GetAsync(cacheKey);

    if (cachedResponse is not null)
    {
      _logger.LogInformation("Chave de idempotência {IdempotencyKey} encontrada no cache. Retornando resposta armazenada.", idempotencyKey.ToString() ?? String.Empty);
      await RestoreResponseFromCache(context, cachedResponse);
      return;
    }

    // Se a chave não está no cache, processa a requisição e armazena a resposta.
    var originalBodyStream = context.Response.Body;
    var responseBody = new MemoryStream();
    context.Response.Body = responseBody;

    try
    {
      await _next(context);
    }
    finally
    {
      // Este bloco SEMPRE executa, após o sucesso ou após o handler de exceção ter rodado.
      // 'responseBody' agora contém a resposta final a ser enviada ao cliente.

      // Volta ao início do stream para poder lê-lo.
      responseBody.Seek(0, SeekOrigin.Begin);
      var responseBytes = responseBody.ToArray();

      // Armazena a resposta final (seja de sucesso ou de erro) no cache.
      if (responseBytes.Length > 0)
      {
        await StoreResponseInCache(cacheKey, context.Response.StatusCode, context.Response.ContentType, responseBytes);
      }

      // Copia a resposta final do nosso memory stream de volta para o stream de resposta original.
      responseBody.Seek(0, SeekOrigin.Begin);
      await responseBody.CopyToAsync(originalBodyStream);

      // MUITO IMPORTANTE: Restaura o stream original no contexto.
      context.Response.Body = originalBodyStream;

      // Descarta o memory stream manualmente agora que terminamos.
      await responseBody.DisposeAsync();
    }
  }

  private async Task StoreResponseInCache(string cacheKey, int statusCode, string? contentType, byte[] body)
  {
    var responseToCache = new CachedResponse
    {
      StatusCode = statusCode,
      ContentType = contentType ?? string.Empty,
      Body = Convert.ToBase64String(body)
    };

    var serializedResponse = JsonSerializer.Serialize(responseToCache);
    var cacheOptions = new DistributedCacheEntryOptions
    {
      AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24)
    };

    await _cache.SetStringAsync(cacheKey, serializedResponse, cacheOptions);
  }

  private static async Task RestoreResponseFromCache(HttpContext context, byte[] cachedResponse)
  {
    var cachedResponseString = Encoding.UTF8.GetString(cachedResponse);
    var cachedData = JsonSerializer.Deserialize<CachedResponse>(cachedResponseString);

    if (cachedData is not null)
    {
      context.Response.StatusCode = cachedData.StatusCode;
      context.Response.ContentType = cachedData.ContentType;
      await context.Response.Body.WriteAsync(Convert.FromBase64String(cachedData.Body));
    }
  }

  private sealed class CachedResponse
  {
    public int StatusCode { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
  }
}