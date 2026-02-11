namespace FormulaLabVSO.WorkOrderLine.Forms;

[FormScript("WorkOrderLine.WorkOrderLine")]
[BasedOnRow(typeof(WorkOrderLineRow), CheckNames = true)]
public class WorkOrderLineForm
{
    public Guid WorkOrderLineId { get; set; }
    public int WorkOrderId { get; set; }
    public int FormulaLineId { get; set; }
    public int IngredientCodeMapId { get; set; }
    public decimal QtyMlScaled { get; set; }
    public string StockIdUsed { get; set; }
    public int PouredByUserId { get; set; }
    public DateTime PouredOn { get; set; }
    public string WorkOrderStatus { get; set; }
}