using MyRow = FormulaLabVSO.Request.RequestRow;

namespace FormulaLabVSO.Request;

public interface IRequestSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class RequestSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IRequestSaveHandler
{
    protected override void BeforeSave()
    {
        base.BeforeSave();

        var userIdStr = Context.User?.GetIdentifier();
        int? userId = string.IsNullOrEmpty(userIdStr)
            ? null
            : Convert.ToInt32(userIdStr);

        var now = DateTime.UtcNow;

        // ✅ on create
        if (IsCreate)
        {
            Row.CreatedByUserId = userId;
            Row.CreatedOn = now;
        }

        // ✅ always update
        Row.UpdatedOn = now;
    }
}
