using MyRow = FormulaLabVSO.Feedback.FeedbackRow;

namespace FormulaLabVSO.Feedback;

public interface IFeedbackSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class FeedbackSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IFeedbackSaveHandler
{
}