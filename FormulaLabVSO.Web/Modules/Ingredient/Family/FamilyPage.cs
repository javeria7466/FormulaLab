namespace FormulaLabVSO.Ingredient.Pages;

[PageAuthorize(typeof(FamilyRow))]
public class FamilyPage : Controller
{
    [Route("Ingredient/Family")]
    public ActionResult Index()
    {
        return this.GridPage<FamilyRow>("@/Ingredient/Family/FamilyPage");
    }
}