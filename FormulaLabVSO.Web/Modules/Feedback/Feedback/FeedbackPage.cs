namespace FormulaLabVSO.Feedback.Pages;

[PageAuthorize(typeof(FeedbackRow))]
public class FeedbackPage : Controller
{
    [Route("Feedback/Feedback")]
    public ActionResult Index()
    {
        return this.GridPage<FeedbackRow>("@/Feedback/Feedback/FeedbackPage");
    }
}