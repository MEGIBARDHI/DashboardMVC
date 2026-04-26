namespace DashboardMVC.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalUsers { get; set; }
        public decimal CurrentMonthSales { get; set; }
        public decimal PreviousMonthSales { get; set; }
        public double SalesGrowthPercentage { get; set; }
        public bool IsSalesGrowthPositive { get; set; }
        public int TotalOrders { get; set; }
    }

    public class ProductTableDto
    {
        public int Draw { get; set; }
        public int RecordsTotal { get; set; }
        public int RecordsFiltered { get; set; }
        public List<ProductRowDto> Data { get; set; } = new();
    }

    public class ProductRowDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    public class MonthlyOrdersDto
    {
        public List<string> Labels { get; set; } = new();
        public List<int> Values { get; set; } = new();
    }

    public class MonthlySalesDto
    {
        public List<string> Labels { get; set; } = new();
        public List<decimal> Values { get; set; } = new();
    }
}
