using MyRow = FormulaLabVSO.Ingredient.IngredientStockRow;

namespace FormulaLabVSO.Ingredient;

public interface IIngredientStockDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class IngredientStockDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IIngredientStockDeleteHandler
{
}