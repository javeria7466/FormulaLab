namespace FormulaLabVSO.Request;

[ConnectionKey("Default"), Module("Request"), TableName("Request")]
[DisplayName("Request"), InstanceName("Request")]
[ReadPermission("Request:General")]
[ModifyPermission("Request:General")]
[ServiceLookupPermission("Request:General")]
public sealed class RequestRow : Row<RequestRow.RowFields>, IIdRow, INameRow
{
    const string jCreatedByUser = nameof(jCreatedByUser);

    [DisplayName("Id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayName("Request Id"), Identity, Insertable(false), Updatable(false)]
    public Guid? RequestId { get => fields.RequestId[this]; set => fields.RequestId[this] = value; }

    [DisplayName("Request No"), Size(50), NotNull, QuickSearch, NameProperty]
    public string RequestNo { get => fields.RequestNo[this]; set => fields.RequestNo[this] = value; }

    [DisplayName("Created By User"), ForeignKey(typeof(Administration.UserRow)), LeftJoin(jCreatedByUser)]
    [TextualField(nameof(CreatedByUserUsername)), LookupEditor(typeof(Administration.UserRow), Async = true)]
    public int? CreatedByUserId { get => fields.CreatedByUserId[this]; set => fields.CreatedByUserId[this] = value; }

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

    [DisplayName("Updated On"), Insertable(false), Updatable(false)]
    public DateTime? UpdatedOn { get => fields.UpdatedOn[this]; set => fields.UpdatedOn[this] = value; }

    [DisplayName("Created By User Username"), Origin(jCreatedByUser, nameof(Administration.UserRow.Username))]
    public string CreatedByUserUsername { get => fields.CreatedByUserUsername[this]; set => fields.CreatedByUserUsername[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field Id;
        public GuidField RequestId;
        public StringField RequestNo;
        public Int32Field CreatedByUserId;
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

        public StringField CreatedByUserUsername;
    }
}