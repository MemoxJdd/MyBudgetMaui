// MyBudgetMaui/Services/MarketService.cs
using Microsoft.EntityFrameworkCore;

using MyBudgetMaui.Data;
using MyBudgetMaui.Data.Dto;

public class MarketService
{
    private readonly BudgetContext _ctx;
    public MarketService(BudgetContext ctx) => _ctx = ctx;

    public Task<List<MarketDto>> GetMarketsAsync()
        => _ctx.Marketler.AsNoTracking()
            .OrderBy(x => x.Ad)
            .Select(x => new MarketDto { Id = x.Id, Ad = x.Ad })
            .ToListAsync();
}
