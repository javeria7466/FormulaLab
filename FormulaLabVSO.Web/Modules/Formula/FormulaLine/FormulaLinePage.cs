namespace FormulaLabVSO.Formula.Pages;

[PageAuthorize(typeof(FormulaLineRow))]
public class FormulaLinePage : Controller
{
    [Route("Formula/FormulaLine")]
    public ActionResult Index()
    {
        return this.GridPage<FormulaLineRow>("@/Formula/FormulaLine/FormulaLinePage");
    }
}