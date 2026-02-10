using MyRow = FormulaLabVSO.IngredientStock.IngredientStockRow;

namespace FormulaLabVSO.IngredientStock;

public interface IIngredientStockListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class IngredientStockListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IIngredientStockListHandler
{
}