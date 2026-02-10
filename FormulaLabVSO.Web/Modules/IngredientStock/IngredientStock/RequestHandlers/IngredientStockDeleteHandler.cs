using MyRow = FormulaLabVSO.IngredientStock.IngredientStockRow;

namespace FormulaLabVSO.IngredientStock;

public interface IIngredientStockDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class IngredientStockDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IIngredientStockDeleteHandler
{
}