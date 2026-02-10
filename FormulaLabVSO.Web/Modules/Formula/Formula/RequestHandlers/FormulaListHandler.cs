using MyRow = FormulaLabVSO.Formula.FormulaRow;

namespace FormulaLabVSO.Formula;

public interface IFormulaListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class FormulaListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IFormulaListHandler
{
}