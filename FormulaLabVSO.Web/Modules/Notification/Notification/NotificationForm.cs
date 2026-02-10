namespace FormulaLabVSO.Notification.Forms;

[FormScript("Notification.Notification")]
[BasedOnRow(typeof(NotificationRow), CheckNames = true)]
public class NotificationForm
{
    public Guid NotificationId { get; set; }
    public string EventType { get; set; }
    public int RequestId { get; set; }
    public int ToUserId { get; set; }
    public string Channel { get; set; }
    public string Message { get; set; }
    public string Status { get; set; }
    public DateTime SentOn { get; set; }

}