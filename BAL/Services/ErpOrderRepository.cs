using MarkantEmailAnalyzer.API.BAL.Interfaces;
using MarkantEmailAnalyzer.API.Data;
using MarkantEmailAnalyzer.API.DTOs.Email;
using Microsoft.EntityFrameworkCore;

namespace MarkantEmailAnalyzer.API.BAL.Services;

public class ErpOrderRepository(PovDbContext dbContext) : IErpOrderRepository
{
    public async Task<IReadOnlyList<ErpOrderCandidate>> SearchAsync(
        ExtractedEmailFactsDto facts,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Orders
            .Include(order => order.Party)
            .AsNoTracking()
            .Where(order => order.Status != "Cancelled")
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(facts.SenderEmail))
        {
            var senderDomain = facts.SenderEmail.Contains('@')
                ? facts.SenderEmail.Split('@').Last()
                : string.Empty;

            query = query.Where(order =>
                order.Party.Email == facts.SenderEmail ||
                (senderDomain != string.Empty && order.Party.Domain == senderDomain) ||
                (facts.PartyName != null && order.Party.NormalizedName.Contains(facts.PartyName.ToLower())));
        }

        if (!string.IsNullOrWhiteSpace(facts.PostalCode))
            query = query.Where(order => order.Party.PostalCode == facts.PostalCode);

        var candidates = await query.Take(50).ToListAsync(cancellationToken);

        return candidates.Select(order => new ErpOrderCandidate
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            OrderType = order.OrderType,
            PartyName = order.Party.Name,
            PartyEmail = order.Party.Email,
            Status = order.Status,
            OrderDate = order.OrderDate,
            ShipToAddress = order.ShipToAddress,
            PostalCode = order.Party.PostalCode,
            City = order.Party.City,
            ItemNumber = order.ItemNumber,
            Gtin = order.Gtin,
            ItemDescription = order.ItemDescription,
            Quantity = order.Quantity,
            Unit = order.Unit
        }).ToList();
    }
}
