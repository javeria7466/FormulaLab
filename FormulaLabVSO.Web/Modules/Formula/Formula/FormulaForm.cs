using FormulaLabVSO.Request;

namespace FormulaLabVSO.Formula.Forms;

[FormScript("Formula.Formula")]
[BasedOnRow(typeof(FormulaRow), CheckNames = true)]
public class FormulaForm
{
 

// ========================
// FORMULA IDENTIFICATION
// ========================
[Category("Formula Info")]
    [HalfWidth]
    public int RequestId { get; set; }

    [HalfWidth]
    public int VersionNo { get; set; }

    [HalfWidth]
    public string FormulaName { get; set; }


    // ========================
    // STATUS & TRACKING
    // ========================
    [Category("Status & Tracking")]
    [HalfWidth]
    public int CreatedByUserId { get; set; }

    [HalfWidth]
    // [EnumEditor] // Uncomment if Status is an enum
    public string Status { get; set; }

}