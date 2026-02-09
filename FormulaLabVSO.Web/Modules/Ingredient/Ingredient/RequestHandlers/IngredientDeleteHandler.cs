using MyRow = FormulaLabVSO.Ingredient.IngredientRow;

namespace FormulaLabVSO.Ingredient;

public interface IIngredientDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class IngredientDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IIngredientDeleteHandler
{
}