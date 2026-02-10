using MyRow = FormulaLabVSO.Formula.FormulaRow;

namespace FormulaLabVSO.Formula;

public interface IFormulaRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class FormulaRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IFormulaRetrieveHandler
{
}