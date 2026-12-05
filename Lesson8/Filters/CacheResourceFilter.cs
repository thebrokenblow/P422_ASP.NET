using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace Lesson8.Filters;

public class CacheResourceFilter : IAsyncResourceFilter
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<CacheResourceFilter> _logger;

    // Время жизни кэша можно задать через атрибут
    public int DurationSeconds { get; set; } = 60;

    public CacheResourceFilter(IMemoryCache cache, ILogger<CacheResourceFilter> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        // 1. Строим ключ кэша из пути + query string
        var path = context.HttpContext.Request.Path.ToString();
        var query = context.HttpContext.Request.QueryString.ToString();
        var cacheKey = $"cache_{path}{query}";

        // 2. Пробуем достать из кэша
        if (_cache.TryGetValue(cacheKey, out IActionResult? cachedResult))
        {
            _logger.LogInformation("Cache HIT for {CacheKey}", cacheKey);
            context.Result = cachedResult; // короткое замыкание
            return;
        }

        _logger.LogInformation("Cache MISS for {CacheKey}", cacheKey);

        // 3. Выполняем конвейер дальше (действие + result filters)
        var executedContext = await next();

        // 4. Кэшируем только успешные ответы
        if (executedContext.Result is ObjectResult { StatusCode: null or 200 } objectResult)
        {
            _cache.Set(cacheKey, objectResult, TimeSpan.FromSeconds(DurationSeconds));
            _logger.LogInformation("Cached result for {CacheKey} on {Duration}s", cacheKey, DurationSeconds);
        }
    }
}