using MyRow = FormulaLabVSO.Ingredient.IngredientStockRow;

namespace FormulaLabVSO.Ingredient;

public interface IIngredientStockListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class IngredientStockListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IIngredientStockListHandler
{
}