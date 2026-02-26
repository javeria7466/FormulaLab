using FormulaLabVSO.Modules.Survey.Survey;
using MyRow = FormulaLabVSO.Survey.SurveyRow;

namespace FormulaLabVSO.Survey;

public interface ISurveySaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class SurveySaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    ISurveySaveHandler
{
    //protected override void BeforeSave()
    //{
    //    base.BeforeSave();

    //    var userIdStr = Context.User?.GetIdentifier();
    //    int? userId = string.IsNullOrEmpty(userIdStr)
    //        ? null
    //        : Convert.ToInt32(userIdStr);

    //    var now = DateTime.UtcNow;

    //    // ✅ on create
    //    if (IsCreate)
    //    {
    //        Row.CreatedByUserId = userId;

    //    }

    //}


    protected override void BeforeSave()
    {
        base.BeforeSave();

        // logged-in user
        int? userId = int.TryParse(Context.User?.GetIdentifier(), out var uid) ? uid : null;

        if (IsCreate)
        {
            // ✅ generate token once
            Row.SurveyUrlToken ??= GenerateSurveyToken();

            // ✅ set creator
            Row.CreatedByUserId ??= userId;
        }
    }

    private static string GenerateSurveyToken()
    {
        return Guid.NewGuid().ToString("N");
    }
}
