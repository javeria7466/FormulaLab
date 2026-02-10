using MyRow = FormulaLabVSO.Notification.NotificationRow;

namespace FormulaLabVSO.Notification;

public interface INotificationListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class NotificationListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    INotificationListHandler
{
}