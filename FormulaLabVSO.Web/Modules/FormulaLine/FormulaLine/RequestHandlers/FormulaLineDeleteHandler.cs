using MyRow = FormulaLabVSO.FormulaLine.FormulaLineRow;

namespace FormulaLabVSO.FormulaLine;

public interface IFormulaLineDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class FormulaLineDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IFormulaLineDeleteHandler
{
}