
//using FormulaLabVSO.Ingredient;
using FormulaLabVSO.Modules.Ingredient.IngredientCodeMap;
using FormulaLabVSO.Modules.Ingredient.IngredientStock;
namespace FormulaLabVSO.Ingredient.Forms;

[FormScript("Ingredient.Ingredient")]
[BasedOnRow(typeof(IngredientRow), CheckNames = true)]
public class IngredientForm
{
    [Tab("Identification")]
    [Category("Identification")]
    [HalfWidth]
    public string IngredientName { get; set; }

    [HalfWidth]
    public string CasNumber { get; set; }

    [HalfWidth]
    public string IngredientType { get; set; }

    [HalfWidth]
    public bool IsActive { get; set; }
    //[Tab("Classification & Supplier")]
    [Category("Classification")]
    [HalfWidth, LookupEditor(typeof(FamilyRow))]
    public int? FamilyId { get; set; }


    [HalfWidth, LookupEditor(typeof(SubFamilyRow), CascadeFrom = "FamilyId")]
    public int? SubFamilyId { get; set; }

    [HalfWidth]
    public string Origin { get; set; }
    
    [Category("Supplier Info")]
    [HalfWidth]
    public string SupplierName { get; set; }
   
    

    [Tab("Ingredient Code")]
    [IngredientCodeMapEditor, HideLabel]
    public List<IngredientCodeMapRow> CodeMapList { get; set; }
    [Tab("Stock")]
    [IngredientStockEditor, HideLabel]
    public List<IngredientStockRow> StockList { get; set; }
}