using MyRow = FormulaLabVSO.WorkOrderLine.WorkOrderLineRow;

namespace FormulaLabVSO.WorkOrderLine;

public interface IWorkOrderLineRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class WorkOrderLineRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IWorkOrderLineRetrieveHandler
{
}