namespace FormulaLabVSO.Formula.Forms;

[FormScript("Formula.Formula")]
[BasedOnRow(typeof(FormulaRow), CheckNames = true)]
public class FormulaForm
{
    public Guid FormulaId { get; set; }
    public int RequestId { get; set; }
    public int VersionNo { get; set; }
    public string FormulaName { get; set; }
    public int CreatedByUserId { get; set; }
    public string Status { get; set; }

}