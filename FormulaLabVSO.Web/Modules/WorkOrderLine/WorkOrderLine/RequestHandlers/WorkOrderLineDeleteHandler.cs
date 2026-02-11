using MyRow = FormulaLabVSO.WorkOrderLine.WorkOrderLineRow;

namespace FormulaLabVSO.WorkOrderLine;

public interface IWorkOrderLineDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class WorkOrderLineDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IWorkOrderLineDeleteHandler
{
}