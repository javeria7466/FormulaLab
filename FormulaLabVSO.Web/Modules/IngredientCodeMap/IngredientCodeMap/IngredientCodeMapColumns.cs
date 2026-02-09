namespace FormulaLabVSO.IngredientCodeMap.Columns;

[ColumnsScript("IngredientCodeMap.IngredientCodeMap")]
[BasedOnRow(typeof(IngredientCodeMapRow), CheckNames = true)]
public class IngredientCodeMapColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int CodeMapId { get; set; }
    [EditLink]
    public string IngredientCode { get; set; }
    public string IngredientName { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}