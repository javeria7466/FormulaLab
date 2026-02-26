namespace FormulaLabVSO.Ingredient.Columns;

[ColumnsScript("Ingredient.Family")]
[BasedOnRow(typeof(FamilyRow), CheckNames = true)]
public class FamilyColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int Id { get; set; }
    public Guid FamilyId { get; set; }
    [EditLink]
    public string FamilyName { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }

}