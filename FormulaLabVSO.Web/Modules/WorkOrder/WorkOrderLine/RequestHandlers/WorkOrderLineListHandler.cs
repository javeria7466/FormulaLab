using MyRow = FormulaLabVSO.WorkOrder.WorkOrderLineRow;

namespace FormulaLabVSO.WorkOrder;

public interface IWorkOrderLineListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class WorkOrderLineListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IWorkOrderLineListHandler
{
}