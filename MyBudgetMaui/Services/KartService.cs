using Microsoft.EntityFrameworkCore;

using MyBudgetMaui.Data;
using MyBudgetMaui.Data.Dto;

namespace MyBudgetMaui.Services;

public class KartService
{
    private readonly BudgetContext _ctx;
    public KartService(BudgetContext ctx) => _ctx = ctx;

    public Task<List<KartDto>> GetKartlarAsync()
        => _ctx.Kartlar.AsNoTracking()
            .OrderBy(x => x.KartAdi)
            .Select(x => new KartDto { Id = x.Id, KartAdi = x.KartAdi })
            .ToListAsync();

    // Mevcut kodun "GetAllAsync" çağırıyorsa uyumluluk için:
    public Task<List<KartDto>> GetAllAsync() => GetKartlarAsync();
}
