namespace FormulaLabVSO.FormulaLine.Columns;

[ColumnsScript("FormulaLine.FormulaLine")]
[BasedOnRow(typeof(FormulaLineRow), CheckNames = true)]
public class FormulaLineColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int Id { get; set; }
    public Guid FormulaLineId { get; set; }
    public string FormulaName { get; set; }
    public string IngredientCodeMapIngredientCode { get; set; }
    public decimal QtyFor100ml { get; set; }
    [EditLink]
    public string NoteType { get; set; }
    public int LineOrder { get; set; }
}