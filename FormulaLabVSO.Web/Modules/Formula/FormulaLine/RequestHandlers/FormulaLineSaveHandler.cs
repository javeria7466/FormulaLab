using MyRow = FormulaLabVSO.Formula.FormulaLineRow;

namespace FormulaLabVSO.Formula;

public interface IFormulaLineSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class FormulaLineSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IFormulaLineSaveHandler
{

}

