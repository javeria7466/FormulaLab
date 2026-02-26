namespace FormulaLabVSO.Ingredient.Forms;

[FormScript("Ingredient.SubFamily")]
[BasedOnRow(typeof(SubFamilyRow), CheckNames = true)]
public class SubFamilyForm
{


    [Category("Classification")]
    [HalfWidth, LookupEditor(typeof(FamilyRow), InplaceAdd = true)]
    public int? FamilyId { get; set; }

    [HalfWidth]
    public string SubFamilyName { get; set; }

    [HalfWidth]
    public bool IsActive { get; set; }

    // CreatedOn will be automatically handled by the database

}