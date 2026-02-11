using MyRow = FormulaLabVSO.WorkOrderLine.WorkOrderLineRow;

namespace FormulaLabVSO.WorkOrderLine;

public interface IWorkOrderLineSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class WorkOrderLineSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IWorkOrderLineSaveHandler
{
}