using MyRow = FormulaLabVSO.Ingredient.FamilyRow;

namespace FormulaLabVSO.Ingredient;

public interface IFamilyDeleteHandler : IDeleteHandler<MyRow, DeleteRequest, DeleteResponse> { }

public class FamilyDeleteHandler(IRequestContext context) :
    DeleteRequestHandler<MyRow, DeleteRequest, DeleteResponse>(context),
    IFamilyDeleteHandler
{
}