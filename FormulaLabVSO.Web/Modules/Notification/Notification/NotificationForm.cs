using FormulaLabVSO.Administration;
using FormulaLabVSO.Modules.Notification.Notification;
using Serenity.ComponentModel;
using System;

namespace FormulaLabVSO.Notification.Forms;

[FormScript("Notification.Notification")]
[BasedOnRow(typeof(NotificationRow), CheckNames = true)]
public class NotificationForm
{


    [Tab("Event")]

    [Category("Event Information")]
    [HalfWidth, Required]
    public string EventType { get; set; }

    [HalfWidth, Required]
    public int? RequestId { get; set; }




    [Tab("Recipient")]

    [Category("Recipient Details")]
    [HalfWidth, Required, LookupEditor(typeof(UserRow))]
    public int? ToUserId { get; set; }

    [HalfWidth]
    public string Channel { get; set; }




    [Tab("Message")]

    [Category("Message Content")]
    [FullWidth]
    [TextAreaEditor(Rows = 4)]
    public string Message { get; set; }




    [Tab("Delivery")]

    [Category("Delivery Status")]
    [HalfWidth]
    public string Status { get; set; }

    [HalfWidth]
    public DateTime? SentOn { get; set; }
}
