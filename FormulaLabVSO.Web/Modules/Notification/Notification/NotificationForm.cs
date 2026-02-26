namespace FormulaLabVSO.Notification.Forms;

[FormScript("Notification.Notification")]
[BasedOnRow(typeof(NotificationRow), CheckNames = true)]
public class NotificationForm
{
    // ========================
    // EVENT INFORMATION
    // ========================
    [Category("Event Information")]
    [HalfWidth, Required]
    public string EventType { get; set; }

    [HalfWidth, Required]
    public int RequestId { get; set; }


    // ========================
    // RECIPIENT DETAILS
    // ========================
    [Category("Recipient Details")]
    [HalfWidth, Required]
    public int ToUserId { get; set; }

    [HalfWidth]
    public string Channel { get; set; }


    // ========================
    // MESSAGE
    // ========================
    [Category("Message")]
    [FullWidth]
    [TextAreaEditor(Rows = 4)]
    public string Message { get; set; }


    // ========================
    // DELIVERY STATUS
    // ========================
    [Category("Delivery Status")]
    [HalfWidth]
    public string Status { get; set; }

    [HalfWidth]
    public DateTime SentOn { get; set; }


}