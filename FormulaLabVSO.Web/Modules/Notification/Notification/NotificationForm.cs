using FormulaLabVSO.Administration;
using FormulaLabVSO.Notification;
using FormulaLabVSO.Request;

[FormScript("Notification.Notification")]
[BasedOnRow(typeof(NotificationRow), CheckNames = true)]
public class NotificationForm
{
    // ========================
    // NOTIFICATION INFO
    // ========================
    [Category("Notification Details")]


    [HalfWidth, Required]
    public string EventType { get; set; }


    // ========================
    // RELATED RECORD
    // ========================
    [Category("Related Request")]
    [HalfWidth]
   
    public int RequestId { get; set; }


    // ========================
    // RECIPIENT
    // ========================
    [Category("Recipient")]
    [HalfWidth]
 // Adjust if using different user row
    public int ToUserId { get; set; }


    // ========================
    // DELIVERY
    // ========================
    [Category("Delivery Settings")]
    [HalfWidth]
    public string Channel { get; set; }   // Email / SMS / In-App

    [HalfWidth]
    public string Status { get; set; }    // Pending / Sent / Failed


    // ========================
    // MESSAGE CONTENT
    // ========================
    [Category("Message Content")]
    [FullWidth]
    [TextAreaEditor(Rows = 5)]
    public string Message { get; set; }


    // ========================
    // SYSTEM TRACKING
    // ========================
    [Category("System Info")]
    [HalfWidth]
    public DateTime SentOn { get; set; }
}
