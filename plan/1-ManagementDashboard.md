# Management Dashboard Plan

## Overview
A high-level operational dashboard for managers providing a bird's-eye view of the entire fragrance lab pipeline — volumes, bottlenecks, team utilization, and inventory health.

## Route & Navigation
- **Page URL:** `/Dashboard/Management`
- **Controller action:** `DashboardPage.Management()` (new action in `DashboardPage.cs`)
- **View:** `ManagementDashboardIndex.cshtml` (new file in `Modules/Common/Dashboard/`)
- **CSS:** `wwwroot/css/management-dashboard.css` (separate CSS file)
- **Navigation:** Add sidebar link under Dashboard → "Management View" (update `NavigationItems.cs`)

## Layout & Sections

### 1. Summary KPI Cards (Top Row)
Six cards across the top (same visual style as the existing dashboard KPI cards):

| KPI | Source | Color |
|-----|--------|-------|
| **Total Active Requests** | Requests NOT in Completed/Cancelled/Rejected | `bg-primary` |
| **Requests Awaiting Action** | Requests in Draft or Submitted status | `bg-info` |
| **Formulas in Lab** | Formulas with status = SubmittedToLab (5) | `bg-warning` |
| **Open Work Orders** | WorkOrders in Draft/Assigned/InProgress (10,20,30) | `bg-secondary` |
| **Avg. Feedback Rating** | Average of `Feedback.Rating` across all feedback | `bg-success` |
| **Low Stock Ingredients** | Count of IngredientStock where QtyOnHand < 5 (hardcoded reorder level) | `bg-danger` |

### 2. Pipeline Overview Table (Left Side — `col-lg-7`)
A full table listing ALL requests with sortable columns:

| Column | Data |
|--------|------|
| Request ID | `R-{Id}` |
| Customer | `CustomerName` |
| Inspiration | `InspirationName` |
| Status | Badge with `RequestStatus` label and color |
| Formulas | Count of formulas for that request |
| Work Orders | Count of work orders for that request |
| Feedback | Latest rating (★) or "Pending" |
| Created | `CreatedOn` formatted |
| Created By | `CreatedByUsername` |

- Clicking a row navigates to `/Request/Request#edit/{Id}`
- Color-coded status badges matching the existing `statusMap`
- Row highlight for requests that have low stock ingredients

### 3. Right-Side Panels (Right Side — `col-lg-5`)

#### 3a. Request Status Breakdown (Donut/Summary Card)
A summary card showing request counts grouped by lifecycle phase:
- **Initiation:** Draft + Submitted
- **Formulation:** AwaitingFormula + FormulaSubmitted
- **Lab & QC:** InProgress + PendingIngredients + ReadyForLab + LabWorkInProgress + InternalQC
- **Client Review:** SurveySent + FeedbackReceived + ReworkRequired
- **Completed:** Completed
- **Cancelled/Rejected:** Cancelled + Rejected

Displayed as a vertical list of labeled bars (colored horizontal bars with counts — no chart library required, just CSS `width: %`).

#### 3b. Low Stock Alerts Table
A compact table of ingredients with stock below threshold:

| Column | Data |
|--------|------|
| Ingredient | `IngredientName` |
| Current Qty | `QtyOnHand` |
| Status | LOW badge |

#### 3c. Recent Work Orders
A compact list of the 5 most recent work orders:

| Column | Data |
|--------|------|
| Work Order ID | Short GUID display |
| Customer | From joined Request |
| Formula | `FormulaName` + version |
| Status | Badge |
| Assigned To | `AssignedToUsername` |

## Controller Endpoints (in existing `DashboardController.cs`)

### `[HttpPost] GetManagementStats()`
Returns `ManagementStatsResponse` DTO:
```
ManagementStatsResponse
├── TotalActiveRequests (int)
├── RequestsAwaitingAction (int)
├── FormulasInLab (int)
├── OpenWorkOrders (int)
├── AvgFeedbackRating (decimal?)
├── LowStockIngredients (int)
```

### `[HttpPost] GetManagementPipelineRequests()`
Returns `List<ManagementPipelineItem>` DTO:
```
ManagementPipelineItem
├── Id (int)
├── RequestId (Guid)
├── CustomerName (string)
├── InspirationName (string)
├── Status (int)
├── FormulaCount (int)
├── WorkOrderCount (int)
├── LatestRating (int?)
├── CreatedOn (DateTime)
├── CreatedByUsername (string)
```

### `[HttpPost] GetManagementStatusBreakdown()`
Returns `List<StatusBreakdownItem>` DTO:
```
StatusBreakdownItem
├── Phase (string)          — e.g. "Initiation", "Formulation"
├── Count (int)
├── ColorClass (string)     — e.g. "bg-primary"
```

### `[HttpPost] GetLowStockIngredients()`
Returns `List<LowStockItem>` DTO:
```
LowStockItem
├── IngredientName (string)
├── QtyOnHand (decimal)
├── UoM (string)
```

### `[HttpPost] GetRecentWorkOrders()`
Returns `List<RecentWorkOrderItem>` DTO:
```
RecentWorkOrderItem
├── Id (int)
├── WorkOrderId (Guid)
├── CustomerName (string)
├── FormulaName (string)
├── FormulaVersion (int?)
├── Status (int)
├── AssignedToUsername (string)
├── CreatedOn (DateTime)
```

## Files to Create/Modify
| Action | File |
|--------|------|
| **Create** | `FormulaLabVSO.Web/Modules/Common/Dashboard/ManagementDashboardIndex.cshtml` |
| **Create** | `FormulaLabVSO.Web/wwwroot/css/management-dashboard.css` |
| **Modify** | `FormulaLabVSO.Web/Modules/Common/Dashboard/DashboardPage.cs` — add `Management()` action |
| **Modify** | `FormulaLabVSO.Web/Modules/Common/Dashboard/DashboardController.cs` — add 5 new endpoints + DTOs |
| **Modify** | `FormulaLabVSO.Web/Modules/Common/Navigation/NavigationItems.cs` — add nav link |
