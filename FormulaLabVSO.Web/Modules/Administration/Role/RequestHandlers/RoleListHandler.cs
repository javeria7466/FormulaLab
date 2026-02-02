using MyRow = FormulaLabVSO.Administration.RoleRow;

namespace FormulaLabVSO.Administration;

public interface IRoleListHandler : IListHandler<MyRow> { }

public class RoleListHandler(IRequestContext context)
    : ListRequestHandler<MyRow>(context), IRoleListHandler
{
}