using MyRow = FormulaLabVSO.FormulaLine.FormulaLineRow;

namespace FormulaLabVSO.FormulaLine;

public interface IFormulaLineListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class FormulaLineListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IFormulaLineListHandler
{
}