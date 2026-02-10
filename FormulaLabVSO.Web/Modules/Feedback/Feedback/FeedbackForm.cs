namespace FormulaLabVSO.Feedback.Forms;

[FormScript("Feedback.Feedback")]
[BasedOnRow(typeof(FeedbackRow), CheckNames = true)]
public class FeedbackForm
{
    public Guid FeedbackId { get; set; }
    public int SurveyId { get; set; }
    public int RequestId { get; set; }
    public string SubmittedBy { get; set; }
    public string FeedbackType { get; set; }
    public string FeedbackText { get; set; }
    public string AudioUrl { get; set; }
    public int Rating { get; set; }

}