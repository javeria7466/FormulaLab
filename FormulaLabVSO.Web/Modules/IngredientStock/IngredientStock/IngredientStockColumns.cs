namespace FormulaLabVSO.IngredientStock.Columns;

[ColumnsScript("IngredientStock.IngredientStock")]
[BasedOnRow(typeof(IngredientStockRow), CheckNames = true)]
public class IngredientStockColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int StockId { get; set; }
    public string IngredientName { get; set; }
    [EditLink]
    public string IngredientCode { get; set; }
    public string Barcode { get; set; }
    public string BatchNo { get; set; }
    public string Location { get; set; }
    public decimal QtyOnHand { get; set; }
    public string UoM { get; set; }
    public decimal RealCostPerKg { get; set; }
    public decimal InternalCostPerKg { get; set; }
    public DateTime ReceivedDate { get; set; }
    public DateTime ExpiryDate { get; set; }
}