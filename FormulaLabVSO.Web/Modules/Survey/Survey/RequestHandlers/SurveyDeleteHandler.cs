using MyRow = FormulaLabVSO.Survey.SurveyRow;

namespace FormulaLabVSO.Survey;

public interface ISurveyDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class SurveyDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    ISurveyDeleteHandler
{
}