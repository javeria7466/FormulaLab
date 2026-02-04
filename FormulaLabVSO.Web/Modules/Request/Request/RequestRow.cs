namespace FormulaLabVSO.Request;

[ConnectionKey("Default"), Module("Request"), TableName("Request")]
[DisplayName("Request"), InstanceName("Request")]
[ReadPermission("Request:General")]
[ModifyPermission("Request:General")]
[ServiceLookupPermission("Request:General")]
public sealed class RequestRow : Row<RequestRow.RowFields>, IIdRow, INameRow
{
    [DisplayName("Request Id"), Identity, Insertable(false), Updatable(false)]
    public int? RequestId { get => fields.RequestId[this]; set => fields.RequestId[this] = value; }

    [DisplayName("Request Guid"), Insertable(false), Updatable(false)]
    public Guid? RequestGuid { get => fields.RequestGuid[this]; set => fields.RequestGuid[this] = value; }

    [DisplayName("Request No"), Size(50), NotNull, QuickSearch, NameProperty]
    public string RequestNo { get => fields.RequestNo[this]; set => fields.RequestNo[this] = value; }

    [DisplayName("Created By User Id"), Size(50)]
    public string CreatedByUserId { get => fields.CreatedByUserId[this]; set => fields.CreatedByUserId[this] = value; }

    [DisplayName("Customer Name"), Size(200)]
    public string CustomerName { get => fields.CustomerName[this]; set => fields.CustomerName[this] = value; }

    [DisplayName("Inspiration Name"), Size(200)]
    public string InspirationName { get => fields.InspirationName[this]; set => fields.InspirationName[this] = value; }

    [DisplayName("Inspiration Links")]
    public string InspirationLinks { get => fields.InspirationLinks[this]; set => fields.InspirationLinks[this] = value; }

    [DisplayName("Final Application")]
    public string FinalApplication { get => fields.FinalApplication[this]; set => fields.FinalApplication[this] = value; }

    [DisplayName("Target Price Point"), Size(18), Scale(2)]
    public decimal? TargetPricePoint { get => fields.TargetPricePoint[this]; set => fields.TargetPricePoint[this] = value; }

    [DisplayName("Requested Volume Ml"), Column("RequestedVolumeML"), Size(18), Scale(2)]
    public decimal? RequestedVolumeMl { get => fields.RequestedVolumeMl[this]; set => fields.RequestedVolumeMl[this] = value; }

    [DisplayName("Notes From Sales")]
    public string NotesFromSales { get => fields.NotesFromSales[this]; set => fields.NotesFromSales[this] = value; }

    [DisplayName("Status"), Size(50)]
    public string Status { get => fields.Status[this]; set => fields.Status[this] = value; }

    [DisplayName("Created On"), Insertable(false), Updatable(false)]
    public DateTime? CreatedOn { get => fields.CreatedOn[this]; set => fields.CreatedOn[this] = value; }

    [DisplayName("Updated On")]
    public DateTime? UpdatedOn { get => fields.UpdatedOn[this]; set => fields.UpdatedOn[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field RequestId;
        public GuidField RequestGuid;
        public StringField RequestNo;
        public StringField CreatedByUserId;
        public StringField CustomerName;
        public StringField InspirationName;
        public StringField InspirationLinks;
        public StringField FinalApplication;
        public DecimalField TargetPricePoint;
        public DecimalField RequestedVolumeMl;
        public StringField NotesFromSales;
        public StringField Status;
        public DateTimeField CreatedOn;
        public DateTimeField UpdatedOn;

    }
}