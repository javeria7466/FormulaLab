namespace FormulaLabVSO.WorkOrder.Forms;

[FormScript("WorkOrder.WorkOrder")]
[BasedOnRow(typeof(WorkOrderRow), CheckNames = true)]
public class WorkOrderForm
{
    public Guid WorkOrderId { get; set; }
    public int RequestId { get; set; }
    public int FormulaId { get; set; }
    public decimal RequestedVolumeMl { get; set; }
    public int AssignedToUserId { get; set; }
    public string Status { get; set; }
   
}