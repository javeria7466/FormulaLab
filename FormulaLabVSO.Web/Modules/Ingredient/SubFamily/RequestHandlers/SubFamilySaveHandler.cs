using MyRow = FormulaLabVSO.Ingredient.SubFamilyRow;

namespace FormulaLabVSO.Ingredient;

public interface ISubFamilySaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class SubFamilySaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    ISubFamilySaveHandler
{
}