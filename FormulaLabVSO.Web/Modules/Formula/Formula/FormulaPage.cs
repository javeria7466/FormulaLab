namespace FormulaLabVSO.Formula.Pages;

[PageAuthorize(typeof(FormulaRow))]
public class FormulaPage : Controller
{
    [Route("Formula/Formula")]
    public ActionResult Index()
    {
        return this.GridPage<FormulaRow>("@/Formula/Formula/FormulaPage");
    }
}