using Microsoft.EntityFrameworkCore;

namespace MarkantEmailAnalyzer.API.Data;

public class PovDbContext(DbContextOptions<PovDbContext> options) : DbContext(options)
{
    public DbSet<PartyEntity> Parties => Set<PartyEntity>();
    public DbSet<OrderEntity> Orders => Set<OrderEntity>();
    public DbSet<EmailCaseEntity> EmailCases => Set<EmailCaseEntity>();
    public DbSet<PredictionEntity> Predictions => Set<PredictionEntity>();
    public DbSet<FeedbackEntity> Feedback => Set<FeedbackEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderEntity>().HasKey(x => x.Id);
        modelBuilder.Entity<PartyEntity>().HasKey(x => x.Id);
        modelBuilder.Entity<EmailCaseEntity>().HasKey(x => x.CaseId);
        modelBuilder.Entity<PredictionEntity>().HasKey(x => x.Id);
        modelBuilder.Entity<FeedbackEntity>().HasKey(x => x.Id);

        modelBuilder.Entity<PartyEntity>().HasMany(x => x.Orders)
            .WithOne(x => x.Party)
            .HasForeignKey(x => x.PartyId);
    }
}

public class PartyEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Domain { get; set; }
    public string? Address { get; set; }
    public string? PostalCode { get; set; }
    public string? City { get; set; }
    public bool Active { get; set; } = true;
    public ICollection<OrderEntity> Orders { get; set; } = [];
}

public class OrderEntity
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string OrderType { get; set; } = string.Empty;
    public int PartyId { get; set; }
    public PartyEntity Party { get; set; } = null!;
    public string Status { get; set; } = string.Empty;
    public DateTime? OrderDate { get; set; }
    public string? ShipToAddress { get; set; }
    public string? ItemNumber { get; set; }
    public string? Gtin { get; set; }
    public string? ItemDescription { get; set; }
    public decimal Quantity { get; set; }
    public string? Unit { get; set; }
}

public class EmailCaseEntity
{
    public string CaseId { get; set; } = string.Empty;
    public string? SenderName { get; set; }
    public string? SenderEmail { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime? ReceivedDateTime { get; set; }
    public string ExtractedFactsJson { get; set; } = "{}";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}

public class PredictionEntity
{
    public int Id { get; set; }
    public string CaseId { get; set; } = string.Empty;
    public string CandidateOrderNumber { get; set; } = string.Empty;
    public double TotalScore { get; set; }
    public string ConfidenceBand { get; set; } = string.Empty;
    public string ResultJson { get; set; } = "{}";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}

public class FeedbackEntity
{
    public int Id { get; set; }
    public string CaseId { get; set; } = string.Empty;
    public string Decision { get; set; } = string.Empty;
    public string? SelectedOrderNumber { get; set; }
    public string? Reviewer { get; set; }
    public string? CorrectionReason { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
}
