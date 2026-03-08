
using Serenity.ComponentModel;
using System;

namespace FormulaLabVSO.Survey.Forms;

[FormScript("Survey.Survey")]
[BasedOnRow(typeof(SurveyRow), CheckNames = true)]
public class SurveyForm
{
    [Category("Survey Information")]
    [HalfWidth]
    public int? RequestId { get; set; }

    [HalfWidth]
    public int? FormulaId { get; set; }

    [Category("Access & Notes")]
    [FullWidth]
    [TextAreaEditor(Rows = 4)]
    public string NotesToDisclose { get; set; }

    [Category("Status & Tracking")]
    [HalfWidth]
    public string Status { get; set; }

    [HalfWidth]
    public DateTime? SentOn { get; set; }
}

