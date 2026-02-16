namespace FormulaLabVSO.IngredientStock.Forms;

[FormScript("IngredientStock.IngredientStock")]
[BasedOnRow(typeof(IngredientStockRow), CheckNames = true)]
public class IngredientStockForm
{
   
        // INGREDIENT & IDENTIFICATION
        // ========================
        [Category("Ingredient Info")]
    [HalfWidth]
    // [LookupEditor(typeof(IngredientRow))] // Optional: use dropdown to select ingredient
    public int IngredientId { get; set; }

    [HalfWidth]
    public string Barcode { get; set; }

    [HalfWidth]
    public string Location { get; set; }


    // ========================
    // QUANTITY & COST
    // ========================
    [Category("Quantity & Cost")]
    [HalfWidth]
    public decimal QtyOnHand { get; set; }

    [HalfWidth]
    public string UoM { get; set; }

    [HalfWidth]
    public decimal RealCostPerKg { get; set; }

    [HalfWidth]
    public decimal InternalCostPerKg { get; set; }


    // ========================
    // DATES
    // ========================
    [Category("Dates")]
    [HalfWidth]
    public DateTime ExpiryDate { get; set; }
}