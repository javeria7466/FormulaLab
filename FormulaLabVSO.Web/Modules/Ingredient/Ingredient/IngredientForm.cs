namespace FormulaLabVSO.Ingredient.Forms;

[FormScript("Ingredient.Ingredient")]
[BasedOnRow(typeof(IngredientRow), CheckNames = true)]
public class IngredientForm
{
    // ========================
    // INGREDIENT IDENTIFICATION
    // ========================
    [Category("Identification")]
    [HalfWidth]
    public string IngredientName { get; set; }

    [HalfWidth]
    public string CasNumber { get; set; }

    [HalfWidth]
    public string IngredientType { get; set; }

    [HalfWidth]
    public bool IsActive { get; set; }


    // ========================
    // CLASSIFICATION
    // ========================
    [Category("Classification")]
    [HalfWidth]
    public string Family { get; set; }

    [HalfWidth]
    public string SubFamily { get; set; }

    [HalfWidth]
    public string Origin { get; set; }


    // ========================
    // SUPPLIER INFORMATION
    // ========================
    [Category("Supplier Info")]
    [HalfWidth]
    public string SupplierName { get; set; }
}
