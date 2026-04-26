using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DashboardMVC.Data;
using DashboardMVC.ViewModels;

namespace DashboardMVC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReportApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var totalUsers = await _context.Users.CountAsync();

            var today = DateTime.Today;
            var currentMonthStart = new DateTime(today.Year, today.Month, 1);
            var previousMonthStart = currentMonthStart.AddMonths(-1);

            var currentMonthSales = await _context.Orders
                .Where(o => o.OrderDate >= currentMonthStart && o.OrderDate < currentMonthStart.AddMonths(1))
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            var previousMonthSales = await _context.Orders
                .Where(o => o.OrderDate >= previousMonthStart && o.OrderDate < currentMonthStart)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            double growthPct = 0;
            if (previousMonthSales > 0)
                growthPct = (double)((currentMonthSales - previousMonthSales) / previousMonthSales * 100);

            var totalOrders = await _context.Orders.CountAsync();

            return Ok(new DashboardViewModel
            {
                TotalUsers = totalUsers,
                CurrentMonthSales = currentMonthSales,
                PreviousMonthSales = previousMonthSales,
                SalesGrowthPercentage = Math.Round(growthPct, 1),
                IsSalesGrowthPositive = growthPct >= 0,
                TotalOrders = totalOrders
            });
        }

        [HttpGet("products")]
        public async Task<IActionResult> GetProducts(
            int draw = 1,
            int start = 0,
            int length = 10,
            [FromQuery(Name = "search[value]")] string? search = null,
            [FromQuery(Name = "order[0][column]")] int orderColumn = 0,
            [FromQuery(Name = "order[0][dir]")] string? sortDir = "asc",
            [FromQuery(Name = "columns[0][data]")] string? col0 = null,
            [FromQuery(Name = "columns[1][data]")] string? col1 = null,
            [FromQuery(Name = "columns[2][data]")] string? col2 = null,
            [FromQuery(Name = "columns[3][data]")] string? col3 = null,
            [FromQuery(Name = "columns[4][data]")] string? col4 = null)
        {
            var columns = new[] { col0, col1, col2, col3, col4 };
            var sortColumn = columns.ElementAtOrDefault(orderColumn) ?? "id";

            var query = _context.Products.AsQueryable();
            var totalRecords = await query.CountAsync();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));

            var filteredRecords = await query.CountAsync();

            query = sortColumn.ToLower() switch
            {
                "name" => sortDir == "asc" ? query.OrderBy(p => p.Name) : query.OrderByDescending(p => p.Name),
                "price" => sortDir == "asc" ? query.OrderBy(p => p.Price) : query.OrderByDescending(p => p.Price),
                "stock" => sortDir == "asc" ? query.OrderBy(p => p.Stock) : query.OrderByDescending(p => p.Stock),
                _ => query.OrderBy(p => p.Id)
            };

            var data = await query
                .Skip(start).Take(length)
                .Select(p => new ProductRowDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock
                })
                .ToListAsync();

            return Ok(new ProductTableDto
            {
                Draw = draw,
                RecordsTotal = totalRecords,
                RecordsFiltered = filteredRecords,
                Data = data
            });
        }

        [HttpGet("monthly-orders")]
        public async Task<IActionResult> GetMonthlyOrders()
        {
            var months = new[] { "Jan", "Shk", "Mar", "Pri", "Maj", "Qer", "Kor", "Gus", "Sht", "Tet", "Nën", "Dhj" };

            var ordersByMonth = await _context.Orders
                .GroupBy(o => o.OrderDate.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToListAsync();

            var labels = new List<string>();
            var values = new List<int>();

            for (int m = 1; m <= 12; m++)
            {
                labels.Add(months[m - 1]);
                values.Add(ordersByMonth.FirstOrDefault(x => x.Month == m)?.Count ?? 0);
            }

            return Ok(new MonthlyOrdersDto { Labels = labels, Values = values });
        }

        [HttpGet("monthly-sales-2026")]
        public async Task<IActionResult> GetMonthlySales2026()
        {
            var months = new[] { "Jan", "Shk", "Mar", "Pri", "Maj", "Qer", "Kor", "Gus", "Sht", "Tet", "Nën", "Dhj" };

            var salesByMonth = await _context.Orders
                .Where(o => o.OrderDate.Year == 2026)
                .GroupBy(o => o.OrderDate.Month)
                .Select(g => new { Month = g.Key, Total = g.Sum(o => o.TotalAmount) })
                .ToListAsync();

            var labels = new List<string>();
            var values = new List<decimal>();

            for (int m = 1; m <= 12; m++)
            {
                labels.Add(months[m - 1]);
                values.Add(salesByMonth.FirstOrDefault(x => x.Month == m)?.Total ?? 0);
            }

            return Ok(new MonthlySalesDto { Labels = labels, Values = values });
        }
    }
}