using MyRow = FormulaLabVSO.FormulaLine.FormulaLineRow;

namespace FormulaLabVSO.FormulaLine;

public interface IFormulaLineSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class FormulaLineSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IFormulaLineSaveHandler
{
}