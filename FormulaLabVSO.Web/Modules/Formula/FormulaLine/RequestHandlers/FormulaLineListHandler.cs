using MyRow = FormulaLabVSO.Formula.FormulaLineRow;

namespace FormulaLabVSO.Formula;

public interface IFormulaLineListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class FormulaLineListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IFormulaLineListHandler
{
}