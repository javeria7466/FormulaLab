
using Serenity.ComponentModel;
using System;

namespace FormulaLabVSO.Survey.Forms;

[FormScript("Survey.Survey")]
[BasedOnRow(typeof(SurveyRow), CheckNames = true)]
public class SurveyForm
{
    // =====================================
    // TAB 1 — GENERAL
    // =====================================

    [Tab("General")]

    [Category("Survey Information")]
    [HalfWidth]
    public int? RequestId { get; set; }

    [HalfWidth]
    public int? FormulaId { get; set; }


    // =====================================
    // TAB 2 — COMMUNICATION
    // =====================================

    [Tab("Communication")]

    [Category("Access & Notes")]
    [FullWidth]
    [TextAreaEditor(Rows = 4)]
    public string NotesToDisclose { get; set; }


    // =====================================
    // TAB 3 — TRACKING
    // =====================================

    [Tab("Tracking")]

    [Category("Status & Tracking")]
    [HalfWidth]
    // Use EnumEditor if Status is mapped to enum in Row
    public string Status { get; set; }

    [HalfWidth]
    public DateTime? SentOn { get; set; }
}

