using MyRow = FormulaLabVSO.Ingredient.IngredientRow;

namespace FormulaLabVSO.Ingredient;

public interface IIngredientRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class IngredientRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IIngredientRetrieveHandler
{
}