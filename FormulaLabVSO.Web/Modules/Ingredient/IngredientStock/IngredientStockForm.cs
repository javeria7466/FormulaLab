using Serenity.ComponentModel;
using System;

namespace FormulaLabVSO.Ingredient.Forms;

[FormScript("Ingredient.IngredientStock")]
[BasedOnRow(typeof(IngredientStockRow), CheckNames = true)]
public class IngredientStockForm
{
   

    [Tab("Ingredient Info")]

    [Category("Identification")]
    [HalfWidth, ServiceLookupEditor(typeof(IngredientRow), Service = "Ingredient/Ingredient/List")]
    public int? IngredientId { get; set; }

    [HalfWidth]
    public string Location { get; set; }

    //[HalfWidth]
    //public string Barcode { get; set; } // Optional if needed



    [Tab("Quantity & Cost")]

    [Category("Stock Details")]
    [HalfWidth, DecimalEditor(MinValue = 0, Decimals = 4)]
    public decimal? QtyOnHand { get; set; }

    [HalfWidth]
    public string UoM { get; set; }

    [HalfWidth, DecimalEditor(MinValue = 0, Decimals = 4)]
    public decimal? RealCostPerKg { get; set; }

    [HalfWidth, DecimalEditor(MinValue = 0, Decimals = 4)]
    public decimal? InternalCostPerKg { get; set; }



    [Tab("Dates")]

    [Category("Expiry Info")]
    [HalfWidth]
    public DateTime? ExpiryDate { get; set; }
}