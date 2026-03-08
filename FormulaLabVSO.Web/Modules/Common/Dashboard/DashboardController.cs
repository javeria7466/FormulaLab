using Dapper;
using Microsoft.AspNetCore.Mvc;
using Serenity.Data;
using FormulaLabVSO.Modules.Request.Request;

namespace FormulaLabVSO.Common;

[Route("Dashboard/[action]")]
public class DashboardController : Controller
{
    private readonly ISqlConnections _sqlConnections;

    public DashboardController(ISqlConnections sqlConnections)
    {
        _sqlConnections = sqlConnections;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GetDashboardStats()
    {
        try
        {
            using var connection = _sqlConnections.NewByKey("Default");
            connection.Open();
            var stats = new DashboardStatsResponse();

            // Get Request counts by status
            try
            {
                var requestCounts = await connection.QueryAsync<StatusCount>(@"
                    SELECT Status, COUNT(*) as Count 
                    FROM Request 
                    GROUP BY Status");

                foreach (var item in requestCounts)
                {
                    switch (item.Status)
                    {
                        case (int)RequestStatus.Draft:
                        case (int)RequestStatus.Submitted:
                            stats.NewRequests += item.Count;
                            break;
                        case (int)RequestStatus.AwaitingFormula:
                        case (int)RequestStatus.FormulaSubmitted:
                            stats.SubmittedRequests += item.Count;
                            break;
                        case (int)RequestStatus.InProgress:
                        case (int)RequestStatus.PendingIngredients:
                        case (int)RequestStatus.ReadyForLab:
                        case (int)RequestStatus.LabWorkInProgress:
                        case (int)RequestStatus.InternalQC:
                            stats.InProgressRequests += item.Count;
                            break;
                        case (int)RequestStatus.SurveySent:
                        case (int)RequestStatus.FeedbackReceived:
                        case (int)RequestStatus.ReworkRequired:
                            stats.PendingFeedback += item.Count;
                            break;
                        case (int)RequestStatus.Completed:
                            stats.CompletedRequests += item.Count;
                            break;
                        case (int)RequestStatus.Cancelled:
                        case (int)RequestStatus.Rejected:
                            stats.CancelledRequests += item.Count;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting request counts: {ex.Message}");
            }

            // Get Formula counts by status
            try
            {
                var formulaCounts = await connection.QueryAsync<StatusCount>(@"
                    SELECT Status, COUNT(*) as Count 
                    FROM Formula 
                    GROUP BY Status");

                foreach (var item in formulaCounts)
                {
                    switch (item.Status)
                    {
                        case 1: stats.DraftFormulas = item.Count; break;     // Draft
                        case 5: stats.LabFormulas = item.Count; break;       // SubmittedToLab
                        case 10: stats.ApprovedFormulas = item.Count; break; // Approved
                        case 20: stats.LockedFormulas = item.Count; break;   // Locked
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting formula counts: {ex.Message}");
            }

            // Get Work Order counts by status
            try
            {
                var workOrderCounts = await connection.QueryAsync<StatusCount>(@"
                    SELECT Status, COUNT(*) as Count 
                    FROM WorkOrder 
                    GROUP BY Status");

                foreach (var item in workOrderCounts)
                {
                    switch (item.Status)
                    {
                        case 1: stats.CreatedWorkOrders = item.Count; break;    // Created
                        case 5: stats.InProgressWorkOrders = item.Count; break; // InProgress
                        case 15: stats.SampleReadyWorkOrders = item.Count; break; // SampleReady
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting work order counts: {ex.Message}");
            }

            // Get Feedback counts
            try
            {
                stats.TotalFeedback = await connection.QueryFirstOrDefaultAsync<int>("SELECT COUNT(*) FROM Feedback");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting feedback counts: {ex.Message}");
            }

            // Get Low Stock ingredient count
            try
            {
                stats.LowStockIngredients = await connection.QueryFirstOrDefaultAsync<int>(@"
                    SELECT COUNT(*) FROM IngredientStock 
                    WHERE Quantity < ReorderLevel");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting low stock count: {ex.Message}");
            }
            connection.Close();
            return Json(stats);
        }
        catch (Exception ex)
        {
            return Json(new { error = ex.Message });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GetKanbanRequests()
    {
        try
        {
            using var connection = _sqlConnections.NewByKey("Default");
            connection.Open();

            var requests = await connection.QueryAsync<KanbanRequestItem>(@"
                SELECT 
                    r.Id,
                    r.RequestId,
                    r.CustomerName,
                    r.InspirationName,
                    r.Status,
                    r.CreatedOn,
                    u.Username as CreatedByUsername,
                    (SELECT COUNT(*) FROM Formula f WHERE f.RequestId = r.Id) as FormulaCount,
                    (SELECT MAX(f.VersionNo) FROM Formula f WHERE f.RequestId = r.Id) as LatestFormulaVersion,
                    (SELECT COUNT(*) FROM WorkOrder w WHERE w.RequestId = r.Id) as WorkOrderCount,
                    (SELECT COUNT(*) FROM Feedback fb WHERE fb.RequestId = r.Id) as FeedbackCount,
                    (SELECT MAX(fb.Rating) FROM Feedback fb WHERE fb.RequestId = r.Id) as LatestRating
                FROM Request r
                LEFT JOIN Users u ON r.CreatedByUserId = u.UserId
                ORDER BY r.CreatedOn DESC");

            return Json(requests);
        }
        catch (Exception ex)
        {
            return Json(new { error = ex.Message });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GetRequestDetail([FromBody] RequestDetailRequest request)
    {
        try
        {
            if (request == null)
                return Json(new { error = "Invalid request data" });

            using var connection = _sqlConnections.NewByKey("Default");
            connection.Open();

            var detail = await connection.QueryFirstOrDefaultAsync<RequestDetailResponse>(@"
                SELECT 
                    r.Id,
                    r.RequestId,
                    r.CustomerName,
                    r.InspirationName,
                    r.FinalApplication,
                    r.TargetPricePoint,
                    r.RequestedVolumeMl,
                    r.NotesFromSales,
                    r.Status,
                    r.CreatedOn,
                    r.UpdatedOn,
                    u.Username as CreatedByUsername
                FROM Request r
                LEFT JOIN Users u ON r.CreatedByUserId = u.UserId
                WHERE r.Id = @RequestId", new { request.RequestId });

            if (detail == null)
                return Json(new { error = "Request not found" });

            // Get formulas for this request
            detail.Formulas = (await connection.QueryAsync<FormulaInfo>(@"
                SELECT 
                    f.Id,
                    f.FormulaId,
                    f.FormulaName,
                    f.VersionNo,
                    f.Status,
                    f.CreatedOn,
                    u.Username as CreatedByUsername
                FROM Formula f
                LEFT JOIN Users u ON f.CreatedByUserId = u.UserId
                WHERE f.RequestId = @RequestId
                ORDER BY f.VersionNo DESC", new { request.RequestId })).ToList();

            // Get work orders for this request
            detail.WorkOrders = (await connection.QueryAsync<WorkOrderInfo>(@"
                SELECT 
                    w.Id,
                    w.WorkOrderId,
                    w.RequestedVolumeMl,
                    w.Status,
                    w.CreatedOn,
                    u.Username as AssignedToUsername,
                    f.FormulaName,
                    f.VersionNo as FormulaVersion
                FROM WorkOrder w
                LEFT JOIN Users u ON w.AssignedToUserId = u.UserId
                LEFT JOIN Formula f ON w.FormulaId = f.Id
                WHERE w.RequestId = @RequestId
                ORDER BY w.CreatedOn DESC", new { request.RequestId })).ToList();

            // Get feedback for this request
            detail.Feedbacks = (await connection.QueryAsync<FeedbackInfo>(@"
                SELECT 
                    fb.Id,
                    fb.FeedbackId,
                    fb.SubmittedBy,
                    fb.FeedbackType,
                    fb.FeedbackText,
                    fb.Rating,
                    fb.SubmittedOn
                FROM Feedback fb
                WHERE fb.RequestId = @RequestId
                ORDER BY fb.SubmittedOn DESC", new { request.RequestId })).ToList();

            // Check stock status for latest formula
            if (detail.Formulas.Any())
            {
                var latestFormulaId = detail.Formulas.First().Id;
                detail.StockStatus = (await connection.QueryAsync<StockStatusInfo>(@"
    SELECT 
        i.IngredientName,
        ISNULL(ist.QtyOnHand, 0) AS Quantity,
        CAST(5.000 AS decimal(12,3)) AS ReorderLevel,
        CASE WHEN ISNULL(ist.QtyOnHand, 0) < CAST(5.000 AS decimal(12,3)) THEN 1 ELSE 0 END AS IsLow
    FROM FormulaLine fl
    INNER JOIN IngredientCodeMap icm ON fl.IngredientCodeMapId = icm.CodeMapId
    INNER JOIN Ingredient i ON icm.IngredientId = i.Id
    LEFT JOIN IngredientStock ist ON ist.IngredientId = i.Id
    WHERE fl.FormulaId = @FormulaId
", new { FormulaId = latestFormulaId })).ToList();
            }

            return Json(detail);
        }
        catch (Exception ex)
        {
            return Json(new { error = ex.Message });
        }
    }

    #region Perfumer Dashboard

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GetPerfumerStats()
    {
        try
        {
            using var connection = _sqlConnections.NewByKey("Default");
            connection.Open();

            var stats = new PerfumerStatsResponse();

            stats.ActiveRequests = await connection.QueryFirstOrDefaultAsync<int>(
                "SELECT COUNT(*) FROM Request WHERE Status IN (40, 50)");

            stats.DraftFormulas = await connection.QueryFirstOrDefaultAsync<int>(
                "SELECT COUNT(*) FROM Formula WHERE Status = 1");

            stats.LabFormulas = await connection.QueryFirstOrDefaultAsync<int>(
                "SELECT COUNT(*) FROM Formula WHERE Status = 5");

            stats.InProgressWorkOrders = await connection.QueryFirstOrDefaultAsync<int>(
                "SELECT COUNT(*) FROM WorkOrder WHERE Status = 30");

            stats.ReworkRequests = await connection.QueryFirstOrDefaultAsync<int>(
                "SELECT COUNT(*) FROM Request WHERE Status = 120");

            return Json(stats);
        }
        catch (Exception ex)
        {
            return Json(new { error = ex.Message });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GetPerfumerRequests()
    {
        try
        {
            using var connection = _sqlConnections.NewByKey("Default");
            connection.Open();

            var requests = await connection.QueryAsync<PerfumerRequestItem>(@"
                SELECT 
                    r.Id,
                    r.RequestId,
                    r.CustomerName,
                    r.InspirationName,
                    r.Status,
                    r.CreatedOn,
                    lf.FormulaName AS LatestFormulaName,
                    lf.VersionNo AS LatestFormulaVersion,
                    lf.Id AS LatestFormulaId,
                    ISNULL(lowStock.LowCount, 0) AS LowStockCount
                FROM Request r
                OUTER APPLY (
                    SELECT TOP 1 f.Id, f.FormulaName, f.VersionNo
                    FROM Formula f WHERE f.RequestId = r.Id
                    ORDER BY f.VersionNo DESC
                ) lf
                OUTER APPLY (
                    SELECT COUNT(*) AS LowCount
                    FROM FormulaLine fl
                    INNER JOIN IngredientCodeMap icm ON fl.IngredientCodeMapId = icm.CodeMapId
                    INNER JOIN Ingredient i ON icm.IngredientId = i.Id
                    LEFT JOIN IngredientStock ist ON ist.IngredientId = i.Id
                    WHERE fl.FormulaId = lf.Id
                      AND ISNULL(ist.QtyOnHand, 0) < 5
                ) lowStock
                WHERE r.Status IN (40, 50, 120)
                ORDER BY r.CreatedOn DESC");

            return Json(requests);
        }
        catch (Exception ex)
        {
            return Json(new { error = ex.Message });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GetPerfumerFormulas()
    {
        try
        {
            using var connection = _sqlConnections.NewByKey("Default");
            connection.Open();

            var formulas = await connection.QueryAsync<PerfumerFormulaItem>(@"
                SELECT TOP 10
                    f.Id,
                    f.FormulaId,
                    f.FormulaName,
                    f.VersionNo,
                    f.Status,
                    r.CustomerName,
                    r.Id AS RequestIntId,
                    f.CreatedOn
                FROM Formula f
                INNER JOIN Request r ON f.RequestId = r.Id
                ORDER BY f.CreatedOn DESC");

            return Json(formulas);
        }
        catch (Exception ex)
        {
            return Json(new { error = ex.Message });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GetPerfumerIngredientAlerts()
    {
        try
        {
            using var connection = _sqlConnections.NewByKey("Default");
            connection.Open();

            var alerts = await connection.QueryAsync<PerfumerIngredientAlert>(@"
                SELECT 
                    i.IngredientName,
                    ISNULL(ist.QtyOnHand, 0) AS QtyOnHand,
                    ISNULL(ist.UoM, 'g') AS UoM,
                    COUNT(DISTINCT f.Id) AS UsedInFormulaCount
                FROM FormulaLine fl
                INNER JOIN Formula f ON fl.FormulaId = f.Id
                INNER JOIN IngredientCodeMap icm ON fl.IngredientCodeMapId = icm.CodeMapId
                INNER JOIN Ingredient i ON icm.IngredientId = i.Id
                LEFT JOIN IngredientStock ist ON ist.IngredientId = i.Id
                WHERE f.Status IN (1, 5)
                  AND ISNULL(ist.QtyOnHand, 0) < 5
                GROUP BY i.IngredientName, ist.QtyOnHand, ist.UoM
                ORDER BY ISNULL(ist.QtyOnHand, 0) ASC");

            return Json(alerts);
        }
        catch (Exception ex)
        {
            return Json(new { error = ex.Message });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GetPerfumerRecentFeedback()
    {
        try
        {
            using var connection = _sqlConnections.NewByKey("Default");
            connection.Open();

            var feedback = await connection.QueryAsync<PerfumerFeedbackItem>(@"
                SELECT TOP 5
                    r.Id AS RequestIntId,
                    r.CustomerName,
                    fb.Rating,
                    fb.FeedbackType,
                    fb.FeedbackText,
                    fb.SubmittedOn
                FROM Feedback fb
                INNER JOIN Request r ON fb.RequestId = r.Id
                ORDER BY fb.SubmittedOn DESC");

            return Json(feedback);
        }
        catch (Exception ex)
        {
            return Json(new { error = ex.Message });
        }
    }

    #endregion

    #region DTOs

    public class StatusCount
    {
        public int Status { get; set; }
        public int Count { get; set; }
    }

    public class DashboardStatsResponse
    {
        // Request stats
        public int NewRequests { get; set; }
        public int SubmittedRequests { get; set; }
        public int InProgressRequests { get; set; }
        public int CompletedRequests { get; set; }
        public int CancelledRequests { get; set; }

        // Formula stats
        public int DraftFormulas { get; set; }
        public int LabFormulas { get; set; }
        public int ApprovedFormulas { get; set; }
        public int LockedFormulas { get; set; }

        // Work Order stats
        public int CreatedWorkOrders { get; set; }
        public int InProgressWorkOrders { get; set; }
        public int SampleReadyWorkOrders { get; set; }

        // Feedback stats
        public int TotalFeedback { get; set; }
        public int PendingFeedback { get; set; }

        // Stock stats
        public int LowStockIngredients { get; set; }
    }

    public class KanbanRequestItem
    {
        public int Id { get; set; }
        public Guid RequestId { get; set; }
        public string CustomerName { get; set; }
        public string InspirationName { get; set; }
        public int Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedByUsername { get; set; }
        public int FormulaCount { get; set; }
        public int? LatestFormulaVersion { get; set; }
        public int WorkOrderCount { get; set; }
        public int FeedbackCount { get; set; }
        public int? LatestRating { get; set; }
    }

    public class RequestDetailRequest
    {
        public int RequestId { get; set; }

        public Guid RequestGuid { get; set; }
    }

    public class RequestDetailResponse
    {
        public int Id { get; set; }
        public Guid RequestId { get; set; }
        public string CustomerName { get; set; }
        public string InspirationName { get; set; }
        public string FinalApplication { get; set; }
        public decimal? TargetPricePoint { get; set; }
        public decimal? RequestedVolumeMl { get; set; }
        public string NotesFromSales { get; set; }
        public int Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string CreatedByUsername { get; set; }
        public List<FormulaInfo> Formulas { get; set; } = new();
        public List<WorkOrderInfo> WorkOrders { get; set; } = new();
        public List<FeedbackInfo> Feedbacks { get; set; } = new();
        public List<StockStatusInfo> StockStatus { get; set; } = new();
    }

    public class FormulaInfo
    {
        public int Id { get; set; }
        public Guid FormulaId { get; set; }
        public string FormulaName { get; set; }
        public int VersionNo { get; set; }
        public int Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedByUsername { get; set; }
    }

    public class WorkOrderInfo
    {
        public int Id { get; set; }
        public Guid WorkOrderId { get; set; }
        public decimal RequestedVolumeMl { get; set; }
        public int Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public string AssignedToUsername { get; set; }
        public string FormulaName { get; set; }
        public int? FormulaVersion { get; set; }
    }

    public class FeedbackInfo
    {
        public int Id { get; set; }
        public Guid FeedbackId { get; set; }
        public string SubmittedBy { get; set; }
        public string FeedbackType { get; set; }
        public string FeedbackText { get; set; }
        public int? Rating { get; set; }
        public DateTime SubmittedOn { get; set; }
    }

    public class StockStatusInfo
    {
        public string IngredientName { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? ReorderLevel { get; set; }
        public bool IsLow { get; set; }
    }

    // Perfumer Dashboard DTOs
    public class PerfumerStatsResponse
    {
        public int ActiveRequests { get; set; }
        public int DraftFormulas { get; set; }
        public int LabFormulas { get; set; }
        public int InProgressWorkOrders { get; set; }
        public int ReworkRequests { get; set; }
    }

    public class PerfumerRequestItem
    {
        public int Id { get; set; }
        public Guid RequestId { get; set; }
        public string CustomerName { get; set; }
        public string InspirationName { get; set; }
        public int Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public string LatestFormulaName { get; set; }
        public int? LatestFormulaVersion { get; set; }
        public int? LatestFormulaId { get; set; }
        public int LowStockCount { get; set; }
    }

    public class PerfumerFormulaItem
    {
        public int Id { get; set; }
        public Guid FormulaId { get; set; }
        public string FormulaName { get; set; }
        public int VersionNo { get; set; }
        public int Status { get; set; }
        public string CustomerName { get; set; }
        public int RequestIntId { get; set; }
        public DateTime CreatedOn { get; set; }
    }

    public class PerfumerIngredientAlert
    {
        public string IngredientName { get; set; }
        public decimal QtyOnHand { get; set; }
        public string UoM { get; set; }
        public int UsedInFormulaCount { get; set; }
    }

    public class PerfumerFeedbackItem
    {
        public int RequestIntId { get; set; }
        public string CustomerName { get; set; }
        public int? Rating { get; set; }
        public string FeedbackType { get; set; }
        public string FeedbackText { get; set; }
        public DateTime SubmittedOn { get; set; }
    }

    #endregion
}
