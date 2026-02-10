using MyRow = FormulaLabVSO.Notification.NotificationRow;

namespace FormulaLabVSO.Notification;

public interface INotificationDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class NotificationDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    INotificationDeleteHandler
{
}