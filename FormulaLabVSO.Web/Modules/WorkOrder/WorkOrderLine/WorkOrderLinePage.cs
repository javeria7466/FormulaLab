namespace FormulaLabVSO.WorkOrder.Pages;

[PageAuthorize(typeof(WorkOrderLineRow))]
public class WorkOrderLinePage : Controller
{
    [Route("WorkOrder/WorkOrderLine")]
    public ActionResult Index()
    {
        return this.GridPage<WorkOrderLineRow>("@/WorkOrder/WorkOrderLine/WorkOrderLinePage");
    }
}