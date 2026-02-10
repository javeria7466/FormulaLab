namespace FormulaLabVSO.Request.Columns;

[ColumnsScript("Request.Request")]
[BasedOnRow(typeof(RequestRow), CheckNames = true)]
public class RequestColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int Id { get; set; }
    public Guid RequestId { get; set; }
    public string CreatedByUserUsername { get; set; }
    [EditLink]
    public string CustomerName { get; set; }
    public string InspirationName { get; set; }
    public string InspirationLinks { get; set; }
    public string FinalApplication { get; set; }
    public decimal TargetPricePoint { get; set; }
    public decimal RequestedVolumeMl { get; set; }
    public string NotesFromSales { get; set; }
    public string Status { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime UpdatedOn { get; set; }
}