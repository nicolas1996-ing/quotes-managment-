using System.Threading.RateLimiting;
using System.Threading.Tasks;

namespace API.Quotes.Limit.services
{
  public class RateLimiterService : IRateLimiterService
  {
    public FixedWindowRateLimiter _globalLimiter { get;  } // request por unidad de tiempo 
    public TokenBucketRateLimiter _symbolLimiter { get;  } // cantidad de tokens que puede usar 
    public FixedWindowRateLimiter _topLimiter { get; } // request por unidad de tiempo 
    public RateLimiterService() {
      _globalLimiter = new FixedWindowRateLimiter(
        new FixedWindowRateLimiterOptions
        {
          PermitLimit = 10,
          Window = TimeSpan.FromSeconds(60),
          QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
          QueueLimit = 10
        }
      );

      _topLimiter = new FixedWindowRateLimiter(
        new FixedWindowRateLimiterOptions
        {
          PermitLimit = 20,
          Window = TimeSpan.FromSeconds(60),
          QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
          QueueLimit = 10
        }
       );

      _symbolLimiter = new TokenBucketRateLimiter(
         new TokenBucketRateLimiterOptions
         {
           TokenLimit = 5,
           QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
           QueueLimit = 0,
           ReplenishmentPeriod = TimeSpan.FromSeconds(30),
           TokensPerPeriod = 5,
           AutoReplenishment = true
         }
        );
    }
    public async Task<bool> AcquireLimit(RateLimiter rateLimiter)
    {
      var aquire = await rateLimiter.AcquireAsync();

      return aquire.IsAcquired;
    }
  }
}
