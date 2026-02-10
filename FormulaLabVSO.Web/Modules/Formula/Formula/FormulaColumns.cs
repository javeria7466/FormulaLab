namespace FormulaLabVSO.Formula.Columns;

[ColumnsScript("Formula.Formula")]
[BasedOnRow(typeof(FormulaRow), CheckNames = true)]
public class FormulaColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int Id { get; set; }
    public Guid FormulaId { get; set; }
    public int VersionNo { get; set; }
    [EditLink]
    public string FormulaName { get; set; }
    public string CreatedByUserUsername { get; set; }
    public string Status { get; set; }
   
}