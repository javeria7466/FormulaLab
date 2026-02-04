using MyRow = FormulaLabVSO.Request.RequestRow;

namespace FormulaLabVSO.Request;

public interface IRequestListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class RequestListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IRequestListHandler
{
}