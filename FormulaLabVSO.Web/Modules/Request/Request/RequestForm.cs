
using Serenity.ComponentModel;
using System;

namespace FormulaLabVSO.Request.Forms;

[FormScript("Request.Request")]
[BasedOnRow(typeof(RequestRow), CheckNames = true)]
public class RequestForm
{
 

    [Tab("Customer & Product")]



    [Category("Customer Details")]
    [HalfWidth, Required]
    public string CustomerName { get; set; }


    [Tab("Product Inspiration")]

    [Category("Product Inspiration")]
    [HalfWidth]
    public string InspirationName { get; set; }

    [FullWidth]
    [TextAreaEditor(Rows = 2)]
    public string InspirationLinks { get; set; }




    [Tab("Commercial")]



    [Category("Commercial Requirements")]
    [HalfWidth]
    public string FinalApplication { get; set; }

    [HalfWidth]
    public decimal? TargetPricePoint { get; set; }

    [HalfWidth]
    public decimal? RequestedVolumeMl { get; set; }




    [Tab("Sales")]

    [Category("Sales Notes")]
    [FullWidth]
    [TextAreaEditor(Rows = 4)]
    public string NotesFromSales { get; set; }


    

 
    [Tab("Workflow")]
    [Category("Workflow")]

    [HalfWidth]
    public string Status { get; set; }
}

