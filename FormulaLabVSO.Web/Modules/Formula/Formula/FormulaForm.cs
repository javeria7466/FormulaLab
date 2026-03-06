
using Serenity.ComponentModel;
using System;

namespace FormulaLabVSO.Formula.Forms;

[FormScript("Formula.Formula")]
[BasedOnRow(typeof(FormulaRow), CheckNames = true)]
public class FormulaForm
{


    [Tab("General")]

    [Category("Formula Information")]
    [HalfWidth]
    public int? RequestId { get; set; }

    [HalfWidth]
    public int? VersionNo { get; set; }

    [HalfWidth]
    public string FormulaName { get; set; }




    [Tab("Workflow")]

    [Category("Status & Tracking")]
    [HalfWidth]

    public string Status { get; set; }
}

