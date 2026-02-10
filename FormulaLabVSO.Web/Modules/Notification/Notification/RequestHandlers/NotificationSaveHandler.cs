using MyRow = FormulaLabVSO.Notification.NotificationRow;

namespace FormulaLabVSO.Notification;

public interface INotificationSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class NotificationSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    INotificationSaveHandler
{
}