using FormulaLabVSO.Request;
using FormulaLabVSO.Survey;

namespace FormulaLabVSO.Feedback.Forms;

[FormScript("Feedback.Feedback")]
[BasedOnRow(typeof(FeedbackRow), CheckNames = true)]
public class FeedbackForm
{

        // FEEDBACK IDENTIFICATION
      
    [Category("Feedback Info")]
  

    [HalfWidth]
    public int SurveyId { get; set; }

    [HalfWidth]

    public int RequestId { get; set; }

  
    // ========================
    // FEEDBACK DETAILS
    // ========================
    [Category("Feedback Details")]
    [HalfWidth]
    public string FeedbackType { get; set; }

    [FullWidth]
    [TextAreaEditor(Rows = 4)]
    public string FeedbackText { get; set; }

    [FullWidth]
    public string AudioUrl { get; set; }

    [HalfWidth]
    public int Rating { get; set; }

}