using FormulaLabVSO.Administration;
using Serenity.ComponentModel;
using System;

namespace FormulaLabVSO.WorkOrder.Forms;

[FormScript("WorkOrder.WorkOrder")]
[BasedOnRow(typeof(WorkOrderRow), CheckNames = true)]
public class WorkOrderForm
{


    [Tab("General")]

    [Category("Work Order Info")]
    [HalfWidth]
    public int? RequestId { get; set; }

    [HalfWidth]
    public int? FormulaId { get; set; }



    [Tab("Volume & Assignment")]

    [Category("Volume & Assignment")]
    [HalfWidth, DecimalEditor(MinValue = 0, Decimals = 4)]
    public decimal? RequestedVolumeMl { get; set; }

    [HalfWidth, LookupEditor(typeof(UserRow))]
    public int? AssignedToUserId { get; set; }




    [Tab("Status")]

    [Category("Status Tracking")]
    [HalfWidth]

    public string Status { get; set; }
}