namespace FormulaLabVSO.Ingredient.Forms;

[FormScript("Ingredient.Ingredient")]
[BasedOnRow(typeof(IngredientRow), CheckNames = true)]
public class IngredientForm
{
    [Category("Identification")]
    [HalfWidth]
    public string IngredientName { get; set; }

    [HalfWidth]
    public string CasNumber { get; set; }

    [HalfWidth]
    public string IngredientType { get; set; }

    [HalfWidth]
    public bool IsActive { get; set; }

    [Category("Classification")]
    [HalfWidth, LookupEditor(typeof(FamilyRow))]
    public int? FamilyId { get; set; }




    [HalfWidth, LookupEditor(typeof(SubFamilyRow))]
    public int? SubFamilyId { get; set; }

    [HalfWidth]
    public string Origin { get; set; }

    [Category("Supplier Info")]
    [HalfWidth]
    public string SupplierName { get; set; }

}