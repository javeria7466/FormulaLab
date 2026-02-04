namespace FormulaLabVSO.Request.Pages;

[PageAuthorize(typeof(RequestRow))]
public class RequestPage : Controller
{
    [Route("Request/Request")]
    public ActionResult Index()
    {
        return this.GridPage<RequestRow>("@/Request/Request/RequestPage");
    }
}