namespace FormulaLabVSO.WorkOrder.Pages;

[PageAuthorize(typeof(WorkOrderRow))]
public class WorkOrderPage : Controller
{
    [Route("WorkOrder/WorkOrder")]
    public ActionResult Index()
    {
        return this.GridPage<WorkOrderRow>("@/WorkOrder/WorkOrder/WorkOrderPage");
    }
}