using MyRow = FormulaLabVSO.WorkOrder.WorkOrderRow;

namespace FormulaLabVSO.WorkOrder;

public interface IWorkOrderSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class WorkOrderSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IWorkOrderSaveHandler
{
}