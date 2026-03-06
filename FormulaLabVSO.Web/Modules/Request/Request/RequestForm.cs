namespace FormulaLabVSO.Request.Forms;

[FormScript("Request.Request")]
[BasedOnRow(typeof(RequestRow), CheckNames = true)]
public class RequestForm
{
    // ========================
    // REQUEST INFO
    // ========================
    //[Category("Request Information")]
    //[HalfWidth, ReadOnly(true)]
    //public Guid RequestId { get; set; }

    //[HalfWidth]
    //public int CreatedByUserId { get; set; }


    // ========================
    // CUSTOMER DETAILS
    // ========================
    [Tab("Customer information")]
    [Category("Customer Details")]
    [HalfWidth, Required]
    public string CustomerName { get; set; }


    // ========================
    // PRODUCT INSPIRATION
    // ========================
    [Tab("Product Inspiration")]
    [Category("Product Inspiration")]
    [HalfWidth]
    public string InspirationName { get; set; }

    [FullWidth]
    [TextAreaEditor(Rows = 2)]
    public string InspirationLinks { get; set; }


    // COMMERCIAL REQUIREMENTS
    [Tab("Commercial")]
    [Category("Commercial Requirements")]
    [HalfWidth]
    public string FinalApplication { get; set; }

    [HalfWidth]
    public decimal TargetPricePoint { get; set; }

    [HalfWidth]
    public decimal RequestedVolumeMl { get; set; }



    // SALES NOTES
    // ========================
    [Tab("Sales")]
    [Category("Sales Notes")]
    [FullWidth]
    [TextAreaEditor(Rows = 4)]
    public string NotesFromSales { get; set; }


    // ========================
    // WORKFLOW
    // ========================
    [Tab("Workflow")]
    [Category("Workflow")]
    [HalfWidth]
    public string Status { get; set; }
}
