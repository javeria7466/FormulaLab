using MyRow = FormulaLabVSO.Request.RequestRow;

namespace FormulaLabVSO.Request;

public interface IRequestSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class RequestSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IRequestSaveHandler
{
}