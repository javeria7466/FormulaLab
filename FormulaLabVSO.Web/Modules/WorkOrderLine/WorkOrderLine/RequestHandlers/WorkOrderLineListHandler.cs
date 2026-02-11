using MyRow = FormulaLabVSO.WorkOrderLine.WorkOrderLineRow;

namespace FormulaLabVSO.WorkOrderLine;

public interface IWorkOrderLineListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class WorkOrderLineListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IWorkOrderLineListHandler
{
}