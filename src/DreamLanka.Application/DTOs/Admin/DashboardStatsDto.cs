namespace DreamLanka.Application.DTOs.Admin;

public class DashboardStatsDto
{
    public int TotalUsers { get; set; }
    public int TotalVendors { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalDeliveryPartners { get; set; }
    public int PendingKYCApprovals { get; set; }
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public int ActiveProducts { get; set; }
    public List<TopVendorDto> TopVendors { get; set; } = new();
    public List<RecentOrderDto> RecentOrders { get; set; } = new();
}

public class TopVendorDto
{
    public Guid VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
}

public class RecentOrderDto
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
}


