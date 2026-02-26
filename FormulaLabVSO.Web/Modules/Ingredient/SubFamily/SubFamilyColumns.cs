namespace FormulaLabVSO.Ingredient.Columns;

[ColumnsScript("Ingredient.SubFamily")]
[BasedOnRow(typeof(SubFamilyRow), CheckNames = true)]
public class SubFamilyColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int Id { get; set; }
    public Guid SubFamilyId { get; set; }
    public string FamilyName { get; set; }
    [EditLink]
    public string SubFamilyName { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }

}