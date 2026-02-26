namespace FormulaLabVSO.Ingredient.Pages;

[PageAuthorize(typeof(IngredientCodeMapRow))]
public class IngredientCodeMapPage : Controller
{
    [Route("Ingredient/IngredientCodeMap")]
    public ActionResult Index()
    {
        return this.GridPage<IngredientCodeMapRow>("@/Ingredient/IngredientCodeMap/IngredientCodeMapPage");
    }
}