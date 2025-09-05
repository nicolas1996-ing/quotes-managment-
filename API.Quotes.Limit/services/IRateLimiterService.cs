using System.Threading.RateLimiting;

namespace API.Quotes.Limit.services
{
  public interface IRateLimiterService
  {
    FixedWindowRateLimiter _globalLimiter { get;  } // request por unidad de tiempo 
    TokenBucketRateLimiter _symbolLimiter { get;  } // cantidad de tokens que puede usar 
    FixedWindowRateLimiter _topLimiter { get;  } // request por unidad de tiempo 
    Task<bool> AcquireLimit(RateLimiter rateLimiter);
  }
}