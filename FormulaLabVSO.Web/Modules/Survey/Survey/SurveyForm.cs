using FormulaLabVSO.Formula;
using FormulaLabVSO.Request;

namespace FormulaLabVSO.Survey.Forms;

[FormScript("Survey.Survey")]
[BasedOnRow(typeof(SurveyRow), CheckNames = true)]
public class SurveyForm
{

  
    [Category("Survey Info")]
    [HalfWidth]
  
    public int RequestId { get; set; }

    [HalfWidth]
  
    public int FormulaId { get; set; }


    // ========================
    // ACCESS & NOTES
    // ========================
    [Category("Access & Notes")]
    [FullWidth]
    public string SurveyUrlToken { get; set; }

    [FullWidth]
    [TextAreaEditor(Rows = 4)]
    public string NotesToDisclose { get; set; }


    // ========================
    // STATUS & TRACKING
    // ========================
    [Category("Status & Tracking")]
    [HalfWidth]
    // [EnumEditor] // Uncomment if Status is an enum
    public string Status { get; set; }

    [HalfWidth]
    public DateTime SentOn { get; set; }

    [HalfWidth]
    public int CreatedByUserId { get; set; }

}