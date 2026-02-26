using MyRow = FormulaLabVSO.Ingredient.FamilyRow;

namespace FormulaLabVSO.Ingredient;

public interface IFamilyListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class FamilyListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    IFamilyListHandler
{
}