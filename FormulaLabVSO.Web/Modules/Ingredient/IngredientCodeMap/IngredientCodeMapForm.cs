using Serenity.ComponentModel;
using System;

namespace FormulaLabVSO.Ingredient.Forms;

[FormScript("Ingredient.IngredientCodeMap")]
[BasedOnRow(typeof(IngredientCodeMapRow), CheckNames = true)]
public class IngredientCodeMapForm
{


    [Tab("General")]

    [Category("Ingredient Mapping")]
    [HalfWidth, LookupEditor(typeof(IngredientRow))]
    public int? IngredientId { get; set; }

    [HalfWidth]
    [DefaultValue(true)]
    public bool? IsActive { get; set; }
}