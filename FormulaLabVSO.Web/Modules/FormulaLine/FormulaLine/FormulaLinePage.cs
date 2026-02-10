namespace FormulaLabVSO.FormulaLine.Pages;

[PageAuthorize(typeof(FormulaLineRow))]
public class FormulaLinePage : Controller
{
    [Route("FormulaLine/FormulaLine")]
    public ActionResult Index()
    {
        return this.GridPage<FormulaLineRow>("@/FormulaLine/FormulaLine/FormulaLinePage");
    }
}