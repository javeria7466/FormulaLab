using FormulaLabVSO.Administration;
using FormulaLabVSO.FormulaLine;
using FormulaLabVSO.IngredientCodeMap;
using FormulaLabVSO.WorkOrder;

namespace FormulaLabVSO.WorkOrderLine.Forms;

[FormScript("WorkOrderLine.WorkOrderLine")]
[BasedOnRow(typeof(WorkOrderLineRow), CheckNames = true)]
public class WorkOrderLineForm
{

    // ========================
    // WORK ORDER LINE IDENTIFICATION
    // ========================
    [Category("Work Order Line Info")]
   

    [HalfWidth]
   
    public int WorkOrderId { get; set; }

    [HalfWidth]
 
    public int FormulaLineId { get; set; }

    [HalfWidth]
   
    public int IngredientCodeMapId { get; set; }


    // ========================
    // QUANTITY & STOCK
    // ========================
    [Category("Quantity & Stock")]
    [HalfWidth]
    public decimal QtyMlScaled { get; set; }

    [HalfWidth]
    public string StockIdUsed { get; set; }


    // ========================
    // POURING & STATUS
    // ========================
    [Category("Pouring Info")]
    [HalfWidth]
    // Optional: select user
    public int PouredByUserId { get; set; }

    [HalfWidth]
    public DateTime PouredOn { get; set; }

    [HalfWidth]
    // [EnumEditor] // Optional if WorkOrderStatus is an enum
    public string WorkOrderStatus { get; set; }
}