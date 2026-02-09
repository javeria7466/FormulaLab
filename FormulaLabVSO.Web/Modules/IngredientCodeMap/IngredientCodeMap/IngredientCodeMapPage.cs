namespace FormulaLabVSO.IngredientCodeMap.Pages;

[PageAuthorize(typeof(IngredientCodeMapRow))]
public class IngredientCodeMapPage : Controller
{
    [Route("IngredientCodeMap/IngredientCodeMap")]
    public ActionResult Index()
    {
        return this.GridPage<IngredientCodeMapRow>("@/IngredientCodeMap/IngredientCodeMap/IngredientCodeMapPage");
    }
}