namespace FormulaLabVSO.Ingredient.Forms;

[FormScript("Ingredient.Family")]
[BasedOnRow(typeof(FamilyRow), CheckNames = true)]
public class FamilyForm
{
    //public Guid FamilyId { get; set; }
    public string FamilyName { get; set; }
    public bool IsActive { get; set; }
 
}