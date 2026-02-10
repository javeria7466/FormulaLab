using MyRow = FormulaLabVSO.FormulaLine.FormulaLineRow;

namespace FormulaLabVSO.FormulaLine;

public interface IFormulaLineRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class FormulaLineRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IFormulaLineRetrieveHandler
{
}