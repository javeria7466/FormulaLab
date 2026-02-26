namespace FormulaLabVSO.Formula.Columns;

[ColumnsScript("Formula.Formula")]
[BasedOnRow(typeof(FormulaRow), CheckNames = true)]
public class FormulaColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int Id { get; set; }
    public Guid FormulaId { get; set; }
    public string RequestCustomerName { get; set; }
    public int VersionNo { get; set; }
    [EditLink]
    public string FormulaName { get; set; }
    public string CreatedByUserUsername { get; set; }
    public int Status { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime UpdatedOn { get; set; }
}