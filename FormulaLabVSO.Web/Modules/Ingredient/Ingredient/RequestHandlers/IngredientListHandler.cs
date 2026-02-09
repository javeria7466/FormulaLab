using MyRow = FormulaLabVSO.Ingredient.IngredientRow;

namespace FormulaLabVSO.Ingredient;

public interface IIngredientListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class IngredientListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IIngredientListHandler
{
}