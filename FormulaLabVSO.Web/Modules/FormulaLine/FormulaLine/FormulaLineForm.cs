using FormulaLabVSO.Formula;
using FormulaLabVSO.IngredientCodeMap;

namespace FormulaLabVSO.FormulaLine.Forms;

[FormScript("FormulaLine.FormulaLine")]
[BasedOnRow(typeof(FormulaLineRow), CheckNames = true)]
public class FormulaLineForm
{ // ========================
  // FORMULA LINE IDENTIFICATION
  // ========================
    [Category("Formula Line Info")]
    [HalfWidth]
    // [LookupEditor(typeof(FormulaRow))] // Uncomment if you want dropdown selection
    public int FormulaId { get; set; }

    [HalfWidth]
    // [LookupEditor(typeof(IngredientCodeMapRow))] // Uncomment if needed
    public int IngredientCodeMapId { get; set; }


    // ========================
    // QUANTITY & NOTES
    // ========================
    [Category("Quantity & Notes")]
    [HalfWidth]
    public decimal QtyFor100ml { get; set; }

    [HalfWidth]
    public string NoteType { get; set; }

    [HalfWidth]
    public int LineOrder { get; set; }
}