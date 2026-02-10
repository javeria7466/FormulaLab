namespace FormulaLabVSO.FormulaLine.Forms;

[FormScript("FormulaLine.FormulaLine")]
[BasedOnRow(typeof(FormulaLineRow), CheckNames = true)]
public class FormulaLineForm
{
    public Guid FormulaLineId { get; set; }
    public int FormulaId { get; set; }
    public int IngredientCodeMapId { get; set; }
    public decimal QtyFor100ml { get; set; }
    public string NoteType { get; set; }
    public int LineOrder { get; set; }
}