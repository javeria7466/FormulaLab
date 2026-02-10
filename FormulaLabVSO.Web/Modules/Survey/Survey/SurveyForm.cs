namespace FormulaLabVSO.Survey.Forms;

[FormScript("Survey.Survey")]
[BasedOnRow(typeof(SurveyRow), CheckNames = true)]
public class SurveyForm
{
    public Guid SurveyId { get; set; }
    public int RequestId { get; set; }
    public int FormulaId { get; set; }
    public string SurveyUrlToken { get; set; }
    public string NotesToDisclose { get; set; }
    public string Status { get; set; }
    public DateTime SentOn { get; set; }
    public int CreatedByUserId { get; set; }

}