using MyRow = FormulaLabVSO.IngredientCodeMap.IngredientCodeMapRow;

namespace FormulaLabVSO.IngredientCodeMap;

public interface IIngredientCodeMapDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class IngredientCodeMapDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IIngredientCodeMapDeleteHandler
{
}