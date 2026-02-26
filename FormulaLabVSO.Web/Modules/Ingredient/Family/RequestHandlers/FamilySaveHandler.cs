using MyRow = FormulaLabVSO.Ingredient.FamilyRow;

namespace FormulaLabVSO.Ingredient;

public interface IFamilySaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class FamilySaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IFamilySaveHandler
{
    protected override void BeforeSave()
    {
        base.BeforeSave();

        if (IsCreate && Row.FamilyId == null)
            Row.FamilyId = Guid.NewGuid();
    }


    protected override void SetInternalFields()
    {
        base.SetInternalFields();

        if (IsCreate && Row.FamilyId == null)
            Row.FamilyId = Guid.NewGuid();
    }
}
