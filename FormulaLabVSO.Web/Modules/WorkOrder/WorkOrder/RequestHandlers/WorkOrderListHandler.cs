using MyRow = FormulaLabVSO.WorkOrder.WorkOrderRow;

namespace FormulaLabVSO.WorkOrder;

public interface IWorkOrderListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class WorkOrderListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IWorkOrderListHandler
{
}