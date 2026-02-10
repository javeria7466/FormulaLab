using MyRow = FormulaLabVSO.WorkOrder.WorkOrderRow;

namespace FormulaLabVSO.WorkOrder;

public interface IWorkOrderDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class WorkOrderDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IWorkOrderDeleteHandler
{
}