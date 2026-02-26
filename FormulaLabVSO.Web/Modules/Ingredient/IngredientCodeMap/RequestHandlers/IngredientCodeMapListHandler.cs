using MyRow = FormulaLabVSO.Ingredient.IngredientCodeMapRow;

namespace FormulaLabVSO.Ingredient;

public interface IIngredientCodeMapListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class IngredientCodeMapListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IIngredientCodeMapListHandler
{
}