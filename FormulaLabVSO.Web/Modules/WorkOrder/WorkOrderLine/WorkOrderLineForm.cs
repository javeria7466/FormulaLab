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
    [Category("Work Order Line Info")]
    [HalfWidth, ServiceLookupEditor(typeof(WorkOrderRow), Service = "WorkOrder/WorkOrder/List")]
    public int? WorkOrderId { get; set; }

    [HalfWidth, ServiceLookupEditor(typeof(FormulaLineRow), Service = "Formula/FormulaLine/List")]
    public int? FormulaLineId { get; set; }

    [HalfWidth, ServiceLookupEditor(typeof(IngredientCodeMapRow), Service = "Ingredient/IngredientCodeMap/List")]
    public int? IngredientCodeMapId { get; set; }

    [Category("Quantity & Stock")]
    [HalfWidth, DecimalEditor(MinValue = 0, Decimals = 4)]
    public decimal? QtyMlScaled { get; set; }

    [HalfWidth]
    public string StockIdUsed { get; set; }

    [Category("Pouring Info")]
    [HalfWidth, LookupEditor(typeof(UserRow))]
    public int? PouredByUserId { get; set; }

    [HalfWidth]
    public DateTime? PouredOn { get; set; }

    [HalfWidth]
    public string WorkOrderStatus { get; set; }
}