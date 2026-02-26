using MyRow = FormulaLabVSO.Ingredient.SubFamilyRow;

namespace FormulaLabVSO.Ingredient;

public interface ISubFamilyRetrieveHandler : IRetrieveHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>> { }

public class SubFamilyRetrieveHandler(IRequestContext context) :
    RetrieveRequestHandler<MyRow, RetrieveRequest, RetrieveResponse<MyRow>>(context),
    ISubFamilyRetrieveHandler
{
}