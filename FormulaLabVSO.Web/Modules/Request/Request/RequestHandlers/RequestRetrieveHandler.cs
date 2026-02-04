using MyRow = FormulaLabVSO.Request.RequestRow;

namespace FormulaLabVSO.Request;

public interface IRequestRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class RequestRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IRequestRetrieveHandler
{
}