using MyRow = FormulaLabVSO.Feedback.FeedbackRow;

namespace FormulaLabVSO.Feedback;

public interface IFeedbackDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class FeedbackDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IFeedbackDeleteHandler
{
}