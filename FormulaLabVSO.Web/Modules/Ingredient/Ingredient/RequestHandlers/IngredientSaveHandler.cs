using MyRow = FormulaLabVSO.Ingredient.IngredientRow;

namespace FormulaLabVSO.Ingredient;

public interface IIngredientSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class IngredientSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IIngredientSaveHandler
{
}