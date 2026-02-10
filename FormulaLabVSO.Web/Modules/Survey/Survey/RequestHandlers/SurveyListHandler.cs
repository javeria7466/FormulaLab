using MyRow = FormulaLabVSO.Survey.SurveyRow;

namespace FormulaLabVSO.Survey;

public interface ISurveyListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class SurveyListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    ISurveyListHandler
{
}