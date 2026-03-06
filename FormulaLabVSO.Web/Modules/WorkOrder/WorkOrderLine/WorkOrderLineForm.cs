using FormulaLabVSO.Administration;
using FormulaLabVSO.Formula;
using FormulaLabVSO.Ingredient;
using Serenity.ComponentModel;
using System;

namespace FormulaLabVSO.WorkOrder.Forms;

[FormScript("WorkOrder.WorkOrderLine")]
[BasedOnRow(typeof(WorkOrderLineRow), CheckNames = true)]
public class WorkOrderLineForm
{
    // =====================================
    // TAB 1 — IDENTIFICATION
    // =====================================

    [Tab("Identification")]

    [Category("Work Order Line Info")]
    [HalfWidth, LookupEditor(typeof(WorkOrderRow))]
    public int? WorkOrderId { get; set; }

    [HalfWidth, LookupEditor(typeof(FormulaLineRow))]
    public int? FormulaLineId { get; set; }

    [HalfWidth, LookupEditor(typeof(IngredientCodeMapRow))]
    public int? IngredientCodeMapId { get; set; }




    [Tab("Quantity & Stock")]

    [Category("Quantity & Stock")]
    [HalfWidth, DecimalEditor(MinValue = 0, Decimals = 4)]
    public decimal? QtyMlScaled { get; set; }

    [HalfWidth]
    public string StockIdUsed { get; set; }



    [Tab("Pouring & Status")]

    [Category("Pouring Info")]
    [HalfWidth, LookupEditor(typeof(UserRow))]
    public int? PouredByUserId { get; set; }

    [HalfWidth]
    public DateTime? PouredOn { get; set; }

    [HalfWidth]

    public string WorkOrderStatus { get; set; }
}