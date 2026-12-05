using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace Lesson8.Filters;

public class CacheResourceFilter(IMemoryCache memoryCache) : IAsyncResourceFilter
{

    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        var path = context.HttpContext.Request.Path;
        var query = context.HttpContext.Request.Query;

        if (memoryCache.TryGetValue($"cache_{path}_{query}", out IActionResult cacheResult))
        {
            context.Result = cacheResult;
            return;
        }

        var contextRequest = await next();

        if (contextRequest.Result is ObjectResult { StatusCode: 200 } objectResult)
        {
            memoryCache.Set($"cache_{path}_{query}", objectResult, TimeSpan.FromSeconds(60));
        }
    }
}