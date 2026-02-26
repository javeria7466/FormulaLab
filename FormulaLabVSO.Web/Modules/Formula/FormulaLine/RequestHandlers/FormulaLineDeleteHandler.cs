using MyRow = FormulaLabVSO.Formula.FormulaLineRow;

namespace FormulaLabVSO.Formula;

public interface IFormulaLineDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class FormulaLineDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IFormulaLineDeleteHandler
{
}