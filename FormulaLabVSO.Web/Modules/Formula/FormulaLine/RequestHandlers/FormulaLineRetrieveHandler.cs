using MyRow = FormulaLabVSO.Formula.FormulaLineRow;

namespace FormulaLabVSO.Formula;

public interface IFormulaLineRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class FormulaLineRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IFormulaLineRetrieveHandler
{
}