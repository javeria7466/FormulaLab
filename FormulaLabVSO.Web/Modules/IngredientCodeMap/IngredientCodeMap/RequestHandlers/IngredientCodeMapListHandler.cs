using MyRow = FormulaLabVSO.IngredientCodeMap.IngredientCodeMapRow;

namespace FormulaLabVSO.IngredientCodeMap;

public interface IIngredientCodeMapListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class IngredientCodeMapListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IIngredientCodeMapListHandler
{
}