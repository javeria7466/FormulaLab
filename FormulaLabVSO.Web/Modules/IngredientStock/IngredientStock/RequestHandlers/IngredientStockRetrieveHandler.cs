using MyRow = FormulaLabVSO.IngredientStock.IngredientStockRow;

namespace FormulaLabVSO.IngredientStock;

public interface IIngredientStockRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class IngredientStockRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IIngredientStockRetrieveHandler
{
}