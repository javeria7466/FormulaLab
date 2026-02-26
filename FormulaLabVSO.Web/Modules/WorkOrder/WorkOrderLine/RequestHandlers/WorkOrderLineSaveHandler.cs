using MyRow = FormulaLabVSO.WorkOrder.WorkOrderLineRow;

namespace FormulaLabVSO.WorkOrder;

public interface IWorkOrderLineSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class WorkOrderLineSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IWorkOrderLineSaveHandler
{
}