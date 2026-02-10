using MyRow = FormulaLabVSO.Survey.SurveyRow;

namespace FormulaLabVSO.Survey;

public interface ISurveySaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class SurveySaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    ISurveySaveHandler
{
}