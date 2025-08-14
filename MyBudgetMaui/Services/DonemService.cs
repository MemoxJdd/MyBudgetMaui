namespace MyBudgetMaui.Services;

public sealed class DonemService
{
    public List<string> GetLastMonths(int count = 12)
    {
        var list = new List<string>();
        var now = DateTime.Now;
        for (int i = 0; i < count; i++)
        {
            list.Add($"{now.AddMonths(-i):yyyy-MM}");
        }
        return list;
    }
}

