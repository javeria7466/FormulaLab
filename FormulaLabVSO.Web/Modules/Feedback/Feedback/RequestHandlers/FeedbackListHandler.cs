using MyRow = FormulaLabVSO.Feedback.FeedbackRow;

namespace FormulaLabVSO.Feedback;

public interface IFeedbackListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class FeedbackListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IFeedbackListHandler
{
}