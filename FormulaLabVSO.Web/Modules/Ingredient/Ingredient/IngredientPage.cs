namespace FormulaLabVSO.Ingredient.Pages;

[PageAuthorize(typeof(IngredientRow))]
public class IngredientPage : Controller
{
    [Route("Ingredient/Ingredient")]
    public ActionResult Index()
    {
        return this.GridPage<IngredientRow>("@/Ingredient/Ingredient/IngredientPage");
    }
}