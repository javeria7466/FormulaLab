
namespace FormulaLabVSO.Common.Pages;

[Route("Dashboard/[action]")]
public class DashboardPage : Controller
{
    [PageAuthorize, HttpGet, Route("~/")]
    public ActionResult Index()
    {
        return View(MVC.Views.Common.Dashboard.DashboardIndex, new DashboardPageModel());
    }

    [PageAuthorize, HttpGet, Route("~/Dashboard/Perfumer")]
    public ActionResult Perfumer()
    {
        return View(MVC.Views.Common.Dashboard.PerfumerDashboardIndex);
    }

    [PageAuthorize, HttpGet, Route("~/Dashboard/Management")]
    public ActionResult Management()
    {
        return View(MVC.Views.Common.Dashboard.ManagementDashboardIndex);
    }
}
