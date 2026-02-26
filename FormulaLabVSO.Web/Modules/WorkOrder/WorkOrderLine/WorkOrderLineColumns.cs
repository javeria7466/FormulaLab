namespace FormulaLabVSO.WorkOrder.Columns;

[ColumnsScript("WorkOrder.WorkOrderLine")]
[BasedOnRow(typeof(WorkOrderLineRow), CheckNames = true)]
public class WorkOrderLineColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int Id { get; set; }
    public Guid WorkOrderLineId { get; set; }
    public int WorkOrderId { get; set; }
    public string FormulaLineNoteType { get; set; }
    public string IngredientCodeMapIngredientCode { get; set; }
    public decimal QtyMlScaled { get; set; }
    [EditLink]
    public string StockIdUsed { get; set; }
    public string PouredByUserUsername { get; set; }
    public DateTime PouredOn { get; set; }
    public string WorkOrderStatus { get; set; }
}