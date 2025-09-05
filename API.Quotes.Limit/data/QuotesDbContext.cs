using API.Quotes.Limit.models;
using Microsoft.EntityFrameworkCore;

namespace API.Quotes.Limit.Data
{
  public class QuotesDbContext : DbContext
  {
    public QuotesDbContext(DbContextOptions<QuotesDbContext> options) : base(options)
    {
    }

    public DbSet<StockQuote> StockQuotes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder);

      // Configurar índices para mejorar el rendimiento
      modelBuilder.Entity<StockQuote>()
          .HasIndex(s => s.Symbol)
          .IsUnique();

      modelBuilder.Entity<StockQuote>()
          .HasIndex(s => s.MarketCap);

      // Seed data inicial
      modelBuilder.Entity<StockQuote>().HasData(
          new StockQuote { Id = 1, Symbol = "APPL1", CompanyName = "Apple Inc. 1", Price = 150.21m, Timestamp = DateTime.UtcNow, MarketCap = 151 },
          new StockQuote { Id = 2, Symbol = "BPPL2", CompanyName = "Bpple Inc. 2", Price = 250.22m, Timestamp = DateTime.UtcNow, MarketCap = 225 },
          new StockQuote { Id = 3, Symbol = "CPPL3", CompanyName = "Cpple Inc. 3", Price = 350.23m, Timestamp = DateTime.UtcNow, MarketCap = 35 },
          new StockQuote { Id = 4, Symbol = "CPPL4", CompanyName = "Cpple Inc. 4", Price = 450.23m, Timestamp = DateTime.UtcNow, MarketCap = 550 },
          new StockQuote { Id = 5, Symbol = "CPPL5", CompanyName = "Cpple Inc. 5", Price = 550.23m, Timestamp = DateTime.UtcNow, MarketCap = 650 },
          new StockQuote { Id = 6, Symbol = "CPPL6", CompanyName = "Cpple Inc. 6", Price = 650.23m, Timestamp = DateTime.UtcNow, MarketCap = 35 },
          new StockQuote { Id = 7, Symbol = "CPPL7", CompanyName = "Cpple Inc. 7", Price = 750.23m, Timestamp = DateTime.UtcNow, MarketCap = 1 }
      );
    }
  }
}
