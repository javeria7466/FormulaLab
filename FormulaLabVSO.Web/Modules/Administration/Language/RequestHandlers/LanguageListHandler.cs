using MyRow = FormulaLabVSO.Administration.LanguageRow;

namespace FormulaLabVSO.Administration;

public interface ILanguageListHandler : IListHandler<MyRow> { }

public class LanguageListHandler(IRequestContext context)
    : ListRequestHandler<MyRow>(context), ILanguageListHandler
{
}