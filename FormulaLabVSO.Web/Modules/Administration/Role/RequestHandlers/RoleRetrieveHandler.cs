using MyRow = FormulaLabVSO.Administration.RoleRow;

namespace FormulaLabVSO.Administration;

public interface IRoleRetrieveHandler : IRetrieveHandler<MyRow> { }
public class RoleRetrieveHandler(IRequestContext context)
    : RetrieveRequestHandler<MyRow>(context), IRoleRetrieveHandler
{
}