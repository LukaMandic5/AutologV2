using AutoLog.Data;
using Microsoft.EntityFrameworkCore;

namespace AutoLog.Services;

public record VehicleStatusRow(
    int Id, string Name, string LicensePlate, int CurrentMileage,
    int KmLeft, int DaysLeft, string Status);

public record CategoryTotal(string Category, decimal Total);
public record MonthTotal(string Label, decimal Expenses, decimal Services);
public record VehicleTotal(string Vehicle, decimal Expenses, decimal Services);

/// <summary>
/// Agregacije za grafike. Sabiranje radimo u memoriji (LINQ to Objects) jer SQLite
/// slabo podržava SUM/GROUP BY nad decimal kolonama, a podataka je malo.
/// </summary>
public class StatsService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public StatsService(IDbContextFactory<AppDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<List<CategoryTotal>> GetCategoryTotalsAsync(int? vehicleId = null)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var query = db.Expenses.AsNoTracking();
        if (vehicleId.HasValue)
        {
            query = query.Where(e => e.VehicleId == vehicleId.Value);
        }

        var list = await query.ToListAsync();
        return list
            .GroupBy(e => e.Category)
            .Select(g => new CategoryTotal(g.Key, g.Sum(x => x.Amount)))
            .OrderByDescending(x => x.Total)
            .ToList();
    }

    public async Task<List<MonthTotal>> GetMonthlyTotalsAsync(int months = 6)
    {
        await using var db = await _factory.CreateDbContextAsync();
        var expenses = await db.Expenses.AsNoTracking().ToListAsync();
        var services = await db.ServiceRecords.AsNoTracking().ToListAsync();

        var start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-(months - 1));
        var result = new List<MonthTotal>();
        for (var i = 0; i < months; i++)
        {
            var m = start.AddMonths(i);
            var exp = expenses
                .Where(e => e.ExpenseDate.Year == m.Year && e.ExpenseDate.Month == m.Month)
                .Sum(e => e.Amount);
            var srv = services
                .Where(s => s.ServiceDate.Year == m.Year && s.ServiceDate.Month == m.Month)
                .Sum(s => s.Cost);
            result.Add(new MonthTotal(m.ToString("MM/yyyy"), exp, srv));
        }

        return result;
    }

    public async Task<List<VehicleTotal>> GetVehicleTotalsAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        var vehicles = await db.Vehicles.AsNoTracking().OrderBy(v => v.Name).ToListAsync();
        var expenses = await db.Expenses.AsNoTracking().ToListAsync();
        var services = await db.ServiceRecords.AsNoTracking().ToListAsync();

        return vehicles
            .Select(v => new VehicleTotal(
                v.Name,
                expenses.Where(e => e.VehicleId == v.Id).Sum(e => e.Amount),
                services.Where(s => s.VehicleId == v.Id).Sum(s => s.Cost)))
            .ToList();
    }
}
