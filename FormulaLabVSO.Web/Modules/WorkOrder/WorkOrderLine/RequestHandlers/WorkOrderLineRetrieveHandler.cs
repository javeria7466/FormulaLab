using MyRow = FormulaLabVSO.WorkOrder.WorkOrderLineRow;

namespace FormulaLabVSO.WorkOrder;

public interface IWorkOrderLineRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class WorkOrderLineRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IWorkOrderLineRetrieveHandler
{
}