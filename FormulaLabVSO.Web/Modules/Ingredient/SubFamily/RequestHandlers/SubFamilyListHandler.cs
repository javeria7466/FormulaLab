using MyRow = FormulaLabVSO.Ingredient.SubFamilyRow;

namespace FormulaLabVSO.Ingredient;

public interface ISubFamilyListHandler : IListHandler<MyRow, ListRequest, ListResponse<MyRow>> { }

public class SubFamilyListHandler(IRequestContext context) :
    ListRequestHandler<MyRow, ListRequest, ListResponse<MyRow>>(context),
    ISubFamilyListHandler
{
}