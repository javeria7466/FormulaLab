using MyRow = FormulaLabVSO.Ingredient.IngredientCodeMapRow;

namespace FormulaLabVSO.Ingredient;

public interface IIngredientCodeMapDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class IngredientCodeMapDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IIngredientCodeMapDeleteHandler
{
}