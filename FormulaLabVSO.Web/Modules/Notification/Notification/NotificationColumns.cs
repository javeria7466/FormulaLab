namespace FormulaLabVSO.Notification.Columns;

[ColumnsScript("Notification.Notification")]
[BasedOnRow(typeof(NotificationRow), CheckNames = true)]
public class NotificationColumns
{
    [EditLink, DisplayName("Db.Shared.RecordId"), AlignRight]
    public int Id { get; set; }
    public Guid NotificationId { get; set; }
    [EditLink]
    public string EventType { get; set; }
    public string RequestCustomerName { get; set; }
    public string ToUserUsername { get; set; }
    public string Channel { get; set; }
    public string Message { get; set; }
    public string Status { get; set; }
    public DateTime SentOn { get; set; }
    public DateTime CreatedOn { get; set; }
}