using Serenity.ComponentModel;
using System;

namespace FormulaLabVSO.Ingredient.Forms;

[FormScript("Ingredient.Ingredient")]
[BasedOnRow(typeof(IngredientRow), CheckNames = true)]
public class IngredientForm
{


    [Tab("General")]

    [Category("Identification")]
    [HalfWidth]
    public string IngredientName { get; set; }

    [HalfWidth]
    public string CasNumber { get; set; }

    [HalfWidth]
    public string IngredientType { get; set; }

    [HalfWidth]
    [DefaultValue(true)]
    public bool? IsActive { get; set; }




    [Tab("Classification")]

    [Category("Family Structure")]
    [HalfWidth, LookupEditor(typeof(FamilyRow))]
    public int? FamilyId { get; set; }

    [HalfWidth, LookupEditor(typeof(SubFamilyRow), CascadeFrom = "FamilyId")]
    public int? SubFamilyId { get; set; }

    [HalfWidth]
    public string Origin { get; set; }




    [Tab("Supplier")]

    [Category("Supplier Information")]
    [HalfWidth]
    public string SupplierName { get; set; }
}
