using MyRow = FormulaLabVSO.WorkOrder.WorkOrderRow;

namespace FormulaLabVSO.WorkOrder;

public interface IWorkOrderRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class WorkOrderRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IWorkOrderRetrieveHandler
{
}