using FormulaLabVSO.Administration;
using FormulaLabVSO.Formula;
using FormulaLabVSO.Request;

namespace FormulaLabVSO.WorkOrder.Forms;

[FormScript("WorkOrder.WorkOrder")]
[BasedOnRow(typeof(WorkOrderRow), CheckNames = true)]
public class WorkOrderForm
{
    [Category("Work Order Info")]

    [HalfWidth]
   
    public int RequestId { get; set; }

    [HalfWidth]
  
    public int FormulaId { get; set; }


    // ========================
    // VOLUME & ASSIGNMENT
    // ========================
    [Category("Volume & Assignment")]
    [HalfWidth]
    public decimal RequestedVolumeMl { get; set; }

    [HalfWidth]

    public int AssignedToUserId { get; set; }


    // ========================
    // STATUS TRACKING
    // ========================
    [Category("Status Tracking")]
    [HalfWidth]
    // [EnumEditor] // Uncomment if Status is an enum
    public string Status { get; set; }
}