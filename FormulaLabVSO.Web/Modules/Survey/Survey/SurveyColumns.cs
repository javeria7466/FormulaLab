namespace FormulaLabVSO.Survey.Columns;

[ColumnsScript("Survey.Survey")]
[BasedOnRow(typeof(SurveyRow), CheckNames = true)]
public class SurveyColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int Id { get; set; }
    public Guid SurveyId { get; set; }
    public string RequestCustomerName { get; set; }
    public string FormulaName { get; set; }
    [EditLink]
    public string SurveyUrlToken { get; set; }
    public string NotesToDisclose { get; set; }
    public string Status { get; set; }
    public DateTime SentOn { get; set; }
    public string CreatedByUserUsername { get; set; }
    public DateTime CreatedOn { get; set; }
}