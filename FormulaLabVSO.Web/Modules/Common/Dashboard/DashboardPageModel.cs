
namespace FormulaLabVSO.Common;

public class DashboardPageModel
{
    // Legacy fields (for backward compatibility)
    public int OpenOrders { get; set; }
    public int ClosedOrderPercent { get; set; }
    public int CustomerCount { get; set; }
    public int ProductCount { get; set; }

    // Fragrance Dashboard KPIs
    public int NewRequests { get; set; }
    public int AwaitingFormula { get; set; }
    public int InLab { get; set; }
    public int AwaitingFeedback { get; set; }
    public int Completed { get; set; }
    public int LowStockAlerts { get; set; }
}