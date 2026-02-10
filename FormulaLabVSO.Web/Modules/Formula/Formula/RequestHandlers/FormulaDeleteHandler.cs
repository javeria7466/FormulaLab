using MyRow = FormulaLabVSO.Formula.FormulaRow;

namespace FormulaLabVSO.Formula;

public interface IFormulaDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class FormulaDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IFormulaDeleteHandler
{
}