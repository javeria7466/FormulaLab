using MyRow = FormulaLabVSO.Ingredient.FamilyRow;

namespace FormulaLabVSO.Ingredient;

public interface IFamilyRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class FamilyRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    IFamilyRetrieveHandler
{
}