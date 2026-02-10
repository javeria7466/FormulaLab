namespace FormulaLabVSO.Notification.Pages;

[PageAuthorize(typeof(NotificationRow))]
public class NotificationPage : Controller
{
    [Route("Notification/Notification")]
    public ActionResult Index()
    {
        return this.GridPage<NotificationRow>("@/Notification/Notification/NotificationPage");
    }
}