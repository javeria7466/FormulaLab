using MyRow = FormulaLabVSO.Formula.FormulaRow;

namespace FormulaLabVSO.Formula;

public interface IFormulaSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class FormulaSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IFormulaSaveHandler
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
            //Row.CreatedOn = now;
        }

     
    }
   

}