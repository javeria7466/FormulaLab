namespace FormulaLabVSO.Ingredient.Pages;

[PageAuthorize(typeof(SubFamilyRow))]
public class SubFamilyPage : Controller
{
    [Route("Ingredient/SubFamily")]
    public ActionResult Index()
    {
        return this.GridPage<SubFamilyRow>("@/Ingredient/SubFamily/SubFamilyPage");
    }
}