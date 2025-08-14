using Supabase;
using MyBudgetMaui.Data.Models;

namespace MyBudgetMaui.Services;

public class KisiRestService
{
    private readonly Client _client;
    private bool _inited;

    public KisiRestService(Client client) => _client = client;

    private async Task EnsureInit() { if (!_inited) { await _client.InitializeAsync(); _inited = true; } }

    public async Task<List<KisiRest>> GetAllAsync()
    {
        await EnsureInit();
        var resp = await _client.From<KisiRest>().Select("*").Get();
        return resp.Models;
    }

    public async Task AddAsync(string ad, string? rol, bool aktif)
    {
        await EnsureInit();
        var m = new KisiRest { Ad = ad.Trim(), Rol = rol?.Trim(), Aktif = aktif };
        await _client.From<KisiRest>().Insert(m);
    }
}
