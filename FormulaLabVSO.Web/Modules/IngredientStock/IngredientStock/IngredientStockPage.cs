namespace FormulaLabVSO.IngredientStock.Pages;

[PageAuthorize(typeof(IngredientStockRow))]
public class IngredientStockPage : Controller
{
    [Route("IngredientStock/IngredientStock")]
    public ActionResult Index()
    {
        return this.GridPage<IngredientStockRow>("@/IngredientStock/IngredientStock/IngredientStockPage");
    }
}