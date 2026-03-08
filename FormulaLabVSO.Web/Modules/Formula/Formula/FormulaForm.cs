using Serenity.ComponentModel;
using System;
using System.Collections.Generic;

namespace FormulaLabVSO.Formula.Forms;

[FormScript("Formula.Formula")]
[BasedOnRow(typeof(FormulaRow), CheckNames = true)]
public class FormulaForm
{
    [Category("Formula Information")]
    [HalfWidth]
    public int? RequestId { get; set; }

    [HalfWidth]
    public int? VersionNo { get; set; }

    [HalfWidth]
    public string FormulaName { get; set; }

    [Category("Status & Tracking")]
    [HalfWidth]
    public string Status { get; set; }

    [Category("Formula Lines")]
    [FormulaLineEditor]
    public List<FormulaLineRow> LineList { get; set; }
}

