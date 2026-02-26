using MyRow = FormulaLabVSO.Ingredient.SubFamilyRow;

namespace FormulaLabVSO.Ingredient;

public interface ISubFamilyDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class SubFamilyDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    ISubFamilyDeleteHandler
{
}