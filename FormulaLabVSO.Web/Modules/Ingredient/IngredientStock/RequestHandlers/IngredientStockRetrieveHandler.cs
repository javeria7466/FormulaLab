using MyRow = FormulaLabVSO.Ingredient.IngredientStockRow;

namespace FormulaLabVSO.Ingredient;

public interface IIngredientStockRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class IngredientStockRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IIngredientStockRetrieveHandler
{
}