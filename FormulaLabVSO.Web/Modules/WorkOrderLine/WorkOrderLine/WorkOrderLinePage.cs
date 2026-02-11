namespace FormulaLabVSO.WorkOrderLine.Pages;

[PageAuthorize(typeof(WorkOrderLineRow))]
public class WorkOrderLinePage : Controller
{
    [Route("WorkOrderLine/WorkOrderLine")]
    public ActionResult Index()
    {
        return this.GridPage<WorkOrderLineRow>("@/WorkOrderLine/WorkOrderLine/WorkOrderLinePage");
    }
}