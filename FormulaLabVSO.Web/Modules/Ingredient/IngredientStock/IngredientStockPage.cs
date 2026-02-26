namespace FormulaLabVSO.Ingredient.Pages;

[PageAuthorize(typeof(IngredientStockRow))]
public class IngredientStockPage : Controller
{
    [Route("Ingredient/IngredientStock")]
    public ActionResult Index()
    {
        return this.GridPage<IngredientStockRow>("@/Ingredient/IngredientStock/IngredientStockPage");
    }
}