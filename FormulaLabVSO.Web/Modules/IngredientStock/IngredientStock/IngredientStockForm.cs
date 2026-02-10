namespace FormulaLabVSO.IngredientStock.Forms;

[FormScript("IngredientStock.IngredientStock")]
[BasedOnRow(typeof(IngredientStockRow), CheckNames = true)]
public class IngredientStockForm
{
    public int IngredientId { get; set; }
  //  public string IngredientCode { get; set; }
    public string Barcode { get; set; }
   // public string BatchNo { get; set; }
    public string Location { get; set; }
    public decimal QtyOnHand { get; set; }
    public string UoM { get; set; }
    public decimal RealCostPerKg { get; set; }
    public decimal InternalCostPerKg { get; set; }
   // public DateTime ReceivedDate { get; set; }
    public DateTime ExpiryDate { get; set; }
}