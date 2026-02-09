namespace FormulaLabVSO.Ingredient.Forms;

[FormScript("Ingredient.Ingredient")]
[BasedOnRow(typeof(IngredientRow), CheckNames = true)]
public class IngredientForm
{
    //public Guid IngredientId { get; set; }
    public string IngredientName { get; set; }
    public string CasNumber { get; set; }
    public string Family { get; set; }
    public string SubFamily { get; set; }
    public string Origin { get; set; }
    public string SupplierName { get; set; }
    public string IngredientType { get; set; }
    public bool IsActive { get; set; }
  //  public DateTime CreatedOn { get; set; }
  //  public int CreatedByUserId { get; set; }
}