using MyRow = FormulaLabVSO.IngredientCodeMap.IngredientCodeMapRow;

namespace FormulaLabVSO.IngredientCodeMap;

public interface IIngredientCodeMapRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class IngredientCodeMapRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IIngredientCodeMapRetrieveHandler
{
}