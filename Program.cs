
using MarkantEmailAnalyzer.API.BAL.Interfaces;
using MarkantEmailAnalyzer.API.BAL.Services;
using MarkantEmailAnalyzer.API.Data;
using MarkantEmailAnalyzer.API.Integrations.MicrosoftGraph;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MarkantEmailAnalyzer.API.DAL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));





builder.Services.Configure<GraphOptions>(
    builder.Configuration.GetSection("GraphOptions"));

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddScoped<IGraphAuthService, GraphAuthService>();

builder.Services.AddHttpClient<IGraphService, GraphService>();

builder.Services.AddDbContext<PovDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("PovDatabase")
        ?? "Data Source=pov.db"));

builder.Services.AddScoped<IAttachmentExtractor, AttachmentExtractorService>();
builder.Services.AddScoped<IErpOrderRepository, ErpOrderRepository>();
builder.Services.AddScoped<IOrderMatchingService, OrderMatchingService>();

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    dbContext.Database.Migrate();
}
// hello vishal bhai

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PovDbContext>();
    db.Database.EnsureCreated();

    if (!db.Parties.Any())
    {
        var parties = new[]
        {
            new PartyEntity
            {
                Name = "Sample Customer GmbH",
                NormalizedName = "sample customer gmbh",
                Email = "orders@samplecustomer.de",
                Domain = "samplecustomer.de",
                Address = "Musterstrasse 10",
                PostalCode = "10115",
                City = "Berlin",
                Active = true
            },
            new PartyEntity
            {
                Name = "Example Vendor AG",
                NormalizedName = "example vendor ag",
                Email = "sales@examplevendor.de",
                Domain = "examplevendor.de",
                Address = "Industriestrasse 5",
                PostalCode = "80331",
                City = "Munich",
                Active = true
            }
        };

        db.Parties.AddRange(parties);
        db.SaveChanges();

        db.Orders.AddRange(
            new OrderEntity
            {
                OrderNumber = "SO-1001",
                OrderType = "Sales",
                PartyId = parties[0].Id,
                Status = "Released",
                OrderDate = new DateTime(2026, 11, 25),
                ShipToAddress = "Musterstrasse 10",
                ItemNumber = "SKU-100",
                Gtin = "4000000000012",
                ItemDescription = "Industrial pump",
                Quantity = 10,
                Unit = "PCS"
            },
            new OrderEntity
            {
                OrderNumber = "PO-2001",
                OrderType = "Purchase",
                PartyId = parties[1].Id,
                Status = "Released",
                OrderDate = new DateTime(2026, 11, 27),
                ShipToAddress = "Industriestrasse 5",
                ItemNumber = "SKU-200",
                Gtin = "4000000000029",
                ItemDescription = "Replacement valve",
                Quantity = 25,
                Unit = "PCS"
            });

        db.SaveChanges();
    }
}

app.Run();
