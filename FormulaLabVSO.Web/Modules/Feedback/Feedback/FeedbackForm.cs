using Serenity.ComponentModel;
using System;

namespace FormulaLabVSO.Feedback.Forms;

[FormScript("Feedback.Feedback")]
[BasedOnRow(typeof(FeedbackRow), CheckNames = true)]
public class FeedbackForm
{


    [Tab("General")]

    [Category("Reference Information")]
    [HalfWidth]
    public int? SurveyId { get; set; }

    [HalfWidth]
    public int? RequestId { get; set; }



    [Tab("Feedback")]

    [Category("Feedback Details")]
    [HalfWidth]
    public string FeedbackType { get; set; }

    [FullWidth]
    [TextAreaEditor(Rows = 4)]
    public string FeedbackText { get; set; }




    [Tab("Media & Rating")]

    [Category("Attachments & Evaluation")]
    [FullWidth]
    public string AudioUrl { get; set; }

    [HalfWidth]
    public int? Rating { get; set; }
}