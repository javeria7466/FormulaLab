namespace FormulaLabVSO.Ingredient.Columns;

[ColumnsScript("Ingredient.Ingredient")]
[BasedOnRow(typeof(IngredientRow), CheckNames = true)]
public class IngredientColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int Id { get; set; }
    public Guid IngredientId { get; set; }
    [EditLink]
    public string IngredientName { get; set; }
    public string CasNumber { get; set; }
    public string FamilyName { get; set; }
    public string SubFamilyName { get; set; }
    public string Origin { get; set; }
    public string SupplierName { get; set; }
    public string IngredientType { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public string CreatedByUserUsername { get; set; }
}