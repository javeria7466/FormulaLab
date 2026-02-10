using MyRow = FormulaLabVSO.Notification.NotificationRow;

namespace FormulaLabVSO.Notification;

public interface INotificationRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class NotificationRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    INotificationRetrieveHandler
{
}