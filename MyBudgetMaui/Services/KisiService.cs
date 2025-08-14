using Microsoft.EntityFrameworkCore;

using MyBudgetMaui.Data;
using MyBudgetMaui.Data.Entities; // Kisi.Aktif alanı için
using MyBudgetMaui.Data.Dto;

namespace MyBudgetMaui.Services;

public class KisiService
{
    private readonly BudgetContext _ctx;
    public KisiService(BudgetContext ctx) => _ctx = ctx;

    public async Task<List<KisiDto>> GetKisilerAsync(bool sadeceAktif = true)
    {
        IQueryable<Kisi> q = _ctx.Kisiler.AsNoTracking();
        if (sadeceAktif) q = q.Where(x => x.Aktif);

        return await q
            .OrderBy(x => x.Ad)
            .Select(x => new KisiDto { Id = x.Id, Ad = x.Ad, Rol = x.Rol })
            .ToListAsync();
    }

    // Mevcut kodun "GetAllAsync" çağırıyorsa uyumluluk için:
    public Task<List<KisiDto>> GetAllAsync(bool sadeceAktif = true)
        => GetKisilerAsync(sadeceAktif);
}
