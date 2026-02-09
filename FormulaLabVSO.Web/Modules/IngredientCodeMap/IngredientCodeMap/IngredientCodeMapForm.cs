namespace FormulaLabVSO.IngredientCodeMap.Forms;

[FormScript("IngredientCodeMap.IngredientCodeMap")]
[BasedOnRow(typeof(IngredientCodeMapRow), CheckNames = true)]
public class IngredientCodeMapForm
{
    //public string IngredientCode { get; set; }
    public int IngredientId { get; set; }
    public bool IsActive { get; set; }
   // public DateTime CreatedOn { get; set; }
}