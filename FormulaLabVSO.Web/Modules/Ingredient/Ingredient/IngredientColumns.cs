namespace FormulaLabVSO.Ingredient.Columns;

[ColumnsScript("Ingredient.Ingredient")]
[BasedOnRow(typeof(IngredientRow), CheckNames = true)]
public class IngredientColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int IngredientIntId { get; set; }
    public Guid IngredientGuid { get; set; }
    [EditLink]
    public string IngredientName { get; set; }
    public string CasNumber { get; set; }
    public string Family { get; set; }
    public string SubFamily { get; set; }
    public string Origin { get; set; }
    public string SupplierName { get; set; }
    public string IngredientType { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}