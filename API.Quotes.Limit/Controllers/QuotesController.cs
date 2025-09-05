using API.Quotes.Limit.models;
using API.Quotes.Limit.services;
using API.Quotes.Limit.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace API.Quotes.Limit.Controllers
{
   [Route("api/[controller]")]
   [ApiController]
  public class QuotesController : ControllerBase
  {
    private readonly ILogger<QuotesController> _logger;
    private IRateLimiterService _rateLimiterService;
    private readonly IDatabase _redisDb;
    private readonly QuotesDbContext _context;

    public QuotesController(
        IRateLimiterService rateLimiterService, 
        IConnectionMultiplexer redisDb, 
        ILogger<QuotesController> logger,
        QuotesDbContext context)
    {
      _logger = logger;
      _redisDb = redisDb.GetDatabase();
      _rateLimiterService = rateLimiterService;
      _context = context;
    }

    // get all 
    [HttpGet]
    public async Task<IActionResult> GetQuotes()
    {
      _logger.LogInformation("Fetching all stock quotes");
      var stockQuotes = await _context.StockQuotes.ToListAsync();
      return Ok(stockQuotes);
    }

    // IActionResult propio de .net
    // Task tiene que ir siempre que sea un método async 
    // get by symbol
    [HttpGet("{symbol}")]
    public async Task<IActionResult> GetQuoteBySymbol(string symbol) {
      if (!(await _rateLimiterService.AcquireLimit(_rateLimiterService._symbolLimiter))){
        Response.Headers["Retry-after"] = "30";
        return StatusCode(
          StatusCodes.Status429TooManyRequests,
          "Symbol limit exceeded. Try again later."
          );
      }

      var stockQuote = await _context.StockQuotes
          .FirstOrDefaultAsync(stockQuote => stockQuote.Symbol.Equals(symbol));
      _logger.LogInformation("Fetching stock quote for symbol");

      if (stockQuote == null) {
        var message = $"Quote for symbol '{symbol}' not found.";
        _logger.LogError(message);
        return NotFound(message);
      }

      return Ok(stockQuote);
    }

    // get top 
    [HttpGet("top/{top}")]
    public async Task<IActionResult> GetTopFiveQuotes(int top)
    {
      if (!(await _rateLimiterService.AcquireLimit(_rateLimiterService._topLimiter))){
        _logger.LogInformation("err");
        Response.Headers["Retry-after"] = "60";
        return StatusCode(
          StatusCodes.Status429TooManyRequests,
          "Top rate limit exceeded. Try again later."
          );
      }

      _logger.LogInformation($"Fetching top {top} stock quotes by market cap");

      // validates
      if (top <= 0) { 
        return BadRequest("Top value must be greater than 0");
      }

      var quotesTop = await _context.StockQuotes
          .OrderByDescending(quoteStock => quoteStock.MarketCap)
          .Take(top)
          .ToListAsync();

      return Ok(quotesTop);
    }

    // get by symbol
    [HttpGet("/bySymbol/{symbol}")]
    public async Task<IActionResult> GetQuoteBySymbolRedis(string symbol)
    {
      var token = "token_bucket:symbol";
      var tokenLimit = 5;
      var refillInterval = TimeSpan.FromSeconds(30);

      var cacheTokenResult = await _redisDb.StringGetWithExpiryAsync(token);
      var currentTokens = (int?)(cacheTokenResult.Value) ?? tokenLimit;
      var ttl = cacheTokenResult.Expiry;

      if(!ttl.HasValue || ttl.Value.TotalSeconds <= 0)
      {
        currentTokens = tokenLimit;
        await _redisDb.StringSetAsync(token, currentTokens, refillInterval);
      }

      if(currentTokens <= 0)
      {
        Response.Headers["Retry-After"] = ttl?.TotalSeconds.ToString() ?? "30";
        return StatusCode(
          StatusCodes.Status429TooManyRequests,
          "Symbol rate limit exceeded. Try again later.");
      }

      await _redisDb.StringSetAsync(token, currentTokens - 1, refillInterval);

      _logger.LogInformation($"Fetching stock quote for symbol: {symbol}");
      var quote = await _context.StockQuotes
          .FirstOrDefaultAsync(x => x.Symbol.Equals(symbol));
      if (quote == null)
      {
        var message = $"Quote for symbol '{symbol}' not found.";
        _logger.LogError(message);
        return NotFound(message);
      }

      return Ok(quote);
    }
  }
}
