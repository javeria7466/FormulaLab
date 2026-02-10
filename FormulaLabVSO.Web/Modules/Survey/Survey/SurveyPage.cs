namespace FormulaLabVSO.Survey.Pages;

[PageAuthorize(typeof(SurveyRow))]
public class SurveyPage : Controller
{
    [Route("Survey/Survey")]
    public ActionResult Index()
    {
        return this.GridPage<SurveyRow>("@/Survey/Survey/SurveyPage");
    }
}