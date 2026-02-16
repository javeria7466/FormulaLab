namespace FormulaLabVSO.Feedback.Columns;

[ColumnsScript("Feedback.Feedback")]
[BasedOnRow(typeof(FeedbackRow), CheckNames = true)]
public class FeedbackColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int Id { get; set; }
    public Guid FeedbackId { get; set; }
    public string SurveyUrlToken { get; set; }
    public string RequestCustomerName { get; set; }
    [EditLink]
    public string SubmittedBy { get; set; }
   
    public string FeedbackType { get; set; }
    public string FeedbackText { get; set; }
    public string AudioUrl { get; set; }
    public int Rating { get; set; }
    public DateTime SubmittedOn { get; set; }
}