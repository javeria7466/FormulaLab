using MyRow = FormulaLabVSO.Formula.FormulaRow;

namespace FormulaLabVSO.Formula;

public interface IFormulaSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class FormulaSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IFormulaSaveHandler
{
}