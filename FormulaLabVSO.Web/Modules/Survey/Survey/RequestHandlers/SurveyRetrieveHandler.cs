using MyRow = FormulaLabVSO.Survey.SurveyRow;

namespace FormulaLabVSO.Survey;

public interface ISurveyRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class SurveyRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    ISurveyRetrieveHandler
{
}