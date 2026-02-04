using MyRow = FormulaLabVSO.Request.RequestRow;

namespace FormulaLabVSO.Request;

public interface IRequestDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class RequestDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IRequestDeleteHandler
{
}