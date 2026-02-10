namespace FormulaLabVSO.WorkOrder.Columns;

[ColumnsScript("WorkOrder.WorkOrder")]
[BasedOnRow(typeof(WorkOrderRow), CheckNames = true)]
public class WorkOrderColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int Id { get; set; }
    public Guid WorkOrderId { get; set; }
    public string RequestCustomerName { get; set; }
    public string FormulaName { get; set; }
    public decimal RequestedVolumeMl { get; set; }
    public string AssignedToUserUsername { get; set; }
    [EditLink]
    public string Status { get; set; }
    public DateTime CreatedOn { get; set; }
}