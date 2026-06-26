using GameStore.Application.Interfaces.UnitOfWork;
using Microsoft.Extensions.Caching.Memory;

namespace GameStore.WebAPI.Middlewares;

public class TotalGamesNumberHeaderMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IMemoryCache _cache;
    private const string TotalGamesCountCacheKey = "TotalGamesCount";

    public TotalGamesNumberHeaderMiddleware(RequestDelegate next, IMemoryCache cache)
    {
        _next = next;
        _cache = cache;
    }

    public async Task InvokeAsync(HttpContext context, IUnitOfWork unitOfWork)
    {
        var totalGamesCount = await _cache.GetOrCreateAsync(TotalGamesCountCacheKey,
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                return await unitOfWork.GameRepository.GetTotalGamesCountAsync();
            });

        context.Response.Headers["x-total-numbers-of-games"] = totalGamesCount.ToString();

        await _next(context);
    }
}
