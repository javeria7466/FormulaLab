namespace FormulaLabVSO.IngredientCodeMap.Forms;

[FormScript("IngredientCodeMap.IngredientCodeMap")]
[BasedOnRow(typeof(IngredientCodeMapRow), CheckNames = true)]
public class IngredientCodeMapForm
{
    // ========================
    // INGREDIENT MAPPING
    // ========================
    [Category("Mapping Info")]
    [HalfWidth]
    // [LookupEditor(typeof(IngredientRow))] // Optional: enable if you want a dropdown
    public int IngredientId { get; set; }

    [HalfWidth]
    public bool IsActive { get; set; }
}