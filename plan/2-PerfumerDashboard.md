# Perfumer Dashboard Plan

## Overview
A focused, workflow-oriented dashboard for perfumers showing their assigned requests, formula workbench status, ingredient availability, and work order progress. This is the perfumer's daily cockpit.

## Route & Navigation
- **Page URL:** `/Dashboard/Perfumer`
- **Controller action:** `DashboardPage.Perfumer()` (new action in `DashboardPage.cs`)
- **View:** `PerfumerDashboardIndex.cshtml` (new file in `Modules/Common/Dashboard/`)
- **CSS:** `wwwroot/css/perfumer-dashboard.css` (separate CSS file)
- **Navigation:** Add sidebar link under Dashboard → "Perfumer View" (update `NavigationItems.cs`)

## Layout & Sections

### 1. Perfumer KPI Cards (Top Row)
Five cards showing the perfumer's personal workload metrics:

| KPI | Source | Color |
|-----|--------|-------|
| **My Active Requests** | Requests in AwaitingFormula/FormulaSubmitted (40, 50) — all (no user filter in v1) | `bg-primary` |
| **Formulas Draft** | Formulas with status = Draft (1) | `bg-info` |
| **Formulas Submitted to Lab** | Formulas with status = SubmittedToLab (5) | `bg-warning` |
| **Work Orders In Progress** | WorkOrders with status = InProgress (30) | `bg-secondary` |
| **Rework Required** | Requests with status = ReworkRequired (120) | `bg-danger` |

### 2. My Requests Queue (Left Side — `col-lg-8`)
A card containing a table of requests currently in the formulation phase, sorted by creation date:

| Column | Data |
|--------|------|
| Request ID | `R-{Id}` — clickable link to `/Request/Request#edit/{Id}` |
| Customer | `CustomerName` |
| Inspiration | `InspirationName` |
| Status | Badge (Awaiting Formula / Formula Submitted / Rework Required) |
| Formula | Latest formula name + version badge, or "Not started" |
| Stock Check | ✅ OK or ⚠️ {count} Low — based on latest formula's ingredient stock |
| Created | `CreatedOn` formatted date |

- Rows with "Rework Required" status should have a subtle red-tinted background
- Rows with stock issues should show a warning icon

### 3. Right-Side Panels (Right Side — `col-lg-4`)

#### 3a. My Formulas Card
A compact list of the perfumer's recent formulas (last 10):

| Column | Data |
|--------|------|
| Formula | `FormulaName` |
| Version | `v{VersionNo}` badge |
| Status | Draft / SubmittedToLab / Approved / Locked — color badge |
| Request | `CustomerName` from joined Request |
| Action | Link icon → `/Formula/Formula#edit/{Id}` |

#### 3b. Ingredient Alerts Card
A focused view of ingredients that are low or out of stock, relevant to active formulas:

| Column | Data |
|--------|------|
| Ingredient | `IngredientName` |
| Available Qty | `QtyOnHand` |
| Status | LOW or OUT badge |

This queries ingredients used in formulas with status Draft or SubmittedToLab that have stock below threshold.

#### 3c. Recent Feedback Card
Latest feedback received on the perfumer's formulas (last 5):

| Column | Data |
|--------|------|
| Request | `R-{RequestId}` + `CustomerName` |
| Rating | ★ stars display |
| Type | `FeedbackType` badge |
| Comment | Truncated `FeedbackText` (first 80 chars) |

## Controller Endpoints (in existing `DashboardController.cs`)

### `[HttpPost] GetPerfumerStats()`
Returns `PerfumerStatsResponse` DTO:
```
PerfumerStatsResponse
├── ActiveRequests (int)         — Requests in status 40, 50
├── DraftFormulas (int)          — Formulas with status 1
├── LabFormulas (int)            — Formulas with status 5
├── InProgressWorkOrders (int)   — WorkOrders with status 30
├── ReworkRequests (int)         — Requests with status 120
```

### `[HttpPost] GetPerfumerRequests()`
Returns `List<PerfumerRequestItem>` DTO:
```
PerfumerRequestItem
├── Id (int)
├── RequestId (Guid)
├── CustomerName (string)
├── InspirationName (string)
├── Status (int)
├── CreatedOn (DateTime)
├── LatestFormulaName (string)
├── LatestFormulaVersion (int?)
├── LatestFormulaId (int?)
├── LowStockCount (int)
```

### `[HttpPost] GetPerfumerFormulas()`
Returns `List<PerfumerFormulaItem>` DTO:
```
PerfumerFormulaItem
├── Id (int)
├── FormulaId (Guid)
├── FormulaName (string)
├── VersionNo (int)
├── Status (int)
├── CustomerName (string)
├── RequestIntId (int)
├── CreatedOn (DateTime)
```

### `[HttpPost] GetPerfumerIngredientAlerts()`
Returns `List<PerfumerIngredientAlert>` DTO:
```
PerfumerIngredientAlert
├── IngredientName (string)
├── QtyOnHand (decimal)
├── UoM (string)
├── UsedInFormulaCount (int)
```

### `[HttpPost] GetPerfumerRecentFeedback()`
Returns `List<PerfumerFeedbackItem>` DTO:
```
PerfumerFeedbackItem
├── RequestIntId (int)
├── CustomerName (string)
├── Rating (int?)
├── FeedbackType (string)
├── FeedbackText (string)
├── SubmittedOn (DateTime)
```

## Files to Create/Modify
| Action | File |
|--------|------|
| **Create** | `FormulaLabVSO.Web/Modules/Common/Dashboard/PerfumerDashboardIndex.cshtml` |
| **Create** | `FormulaLabVSO.Web/wwwroot/css/perfumer-dashboard.css` |
| **Modify** | `FormulaLabVSO.Web/Modules/Common/Dashboard/DashboardPage.cs` — add `Perfumer()` action |
| **Modify** | `FormulaLabVSO.Web/Modules/Common/Dashboard/DashboardController.cs` — add 5 new endpoints + DTOs |
| **Modify** | `FormulaLabVSO.Web/Modules/Common/Navigation/NavigationItems.cs` — add nav link |
