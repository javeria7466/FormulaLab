using MyRow = FormulaLabVSO.Feedback.FeedbackRow;

namespace FormulaLabVSO.Feedback;

public interface IFeedbackRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class FeedbackRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IFeedbackRetrieveHandler
{
}