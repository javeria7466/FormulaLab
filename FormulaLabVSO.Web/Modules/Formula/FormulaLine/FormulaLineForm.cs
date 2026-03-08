using Serenity.ComponentModel;
using System;

namespace FormulaLabVSO.Formula.Forms;

[FormScript("Formula.FormulaLine")]
[BasedOnRow(typeof(FormulaLineRow), CheckNames = true)]
public class FormulaLineForm
{
    [Category("Formula Reference")]
    [HalfWidth]
    public int? FormulaId { get; set; }

    [HalfWidth]
    public int? IngredientCodeMapId { get; set; }

    [Category("Quantity Details")]
    [HalfWidth]
    public decimal? QtyFor100ml { get; set; }

    [HalfWidth]
    public int? LineOrder { get; set; }

    [HalfWidth]
    public string NoteType { get; set; }
}
