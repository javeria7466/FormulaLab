using MyRow = FormulaLabVSO.Ingredient.IngredientCodeMapRow;

namespace FormulaLabVSO.Ingredient;

public interface IIngredientCodeMapRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class IngredientCodeMapRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IIngredientCodeMapRetrieveHandler
{
}