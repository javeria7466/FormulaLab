using MyRow = FormulaLabVSO.Request.RequestRow;

namespace FormulaLabVSO.Request;

public interface IRequestSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class RequestSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IRequestSaveHandler
{
    protected override void SetInternalFields()
    {
        base.SetInternalFields();

        var nowUtc = DateTime.UtcNow;

        // Serenity logged-in user (INT)
        var userId = Convert.ToInt32(Context.User.GetIdentifier());

        if (IsCreate)
        {
            Row.CreatedOn = nowUtc;
            Row.UpdatedOn = nowUtc;

            Row.CreatedByUserId = userId;

            if (Row.RequestId == null || Row.RequestId == Guid.Empty)
                Row.RequestId = Guid.NewGuid();
        }

        if (IsUpdate)
        {
            Row.UpdatedOn = nowUtc;
        }
    }
}