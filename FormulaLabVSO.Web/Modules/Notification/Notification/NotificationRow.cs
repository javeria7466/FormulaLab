

using FormulaLabVSO.Modules.Notification.Notification;

namespace FormulaLabVSO.Notification;

[ConnectionKey("Default"), Module("Notification"), TableName("Notification")]
[DisplayName("Notification"), InstanceName("Notification")]
[ReadPermission("Notification:General")]
[ModifyPermission("Notification:General")]
[ServiceLookupPermission("Notification:General")]
public sealed class NotificationRow : Row<NotificationRow.RowFields>, IIdRow, INameRow
{
    const string jRequest = nameof(jRequest);
    const string jToUser = nameof(jToUser);

    [DisplayName("Id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayName("Notification Id"), Insertable(false), Updatable(false)]
    public Guid? NotificationId { get => fields.NotificationId[this]; set => fields.NotificationId[this] = value; }

    [DisplayName("Event Type"), Size(50), NotNull, QuickSearch, NameProperty]
    public string EventType { get => fields.EventType[this]; set => fields.EventType[this] = value; }

    [DisplayName("Request"), NotNull, ForeignKey(typeof(Request.RequestRow)), LeftJoin(jRequest), TextualField(nameof(RequestCustomerName))]
    [ServiceLookupEditor(typeof(Request.RequestRow), Service = "Request/Request/List")]
    public int? RequestId { get => fields.RequestId[this]; set => fields.RequestId[this] = value; }

    [DisplayName("To User"), NotNull, ForeignKey(typeof(Administration.UserRow)), LeftJoin(jToUser), TextualField(nameof(ToUserUsername))]
    [LookupEditor(typeof(Administration.UserRow), Async = true)]
    public int? ToUserId { get => fields.ToUserId[this]; set => fields.ToUserId[this] = value; }

    [DisplayName("Channel"), Size(20), NotNull]
    public string Channel { get => fields.Channel[this]; set => fields.Channel[this] = value; }

    [DisplayName("Message"), NotNull]
    public string Message { get => fields.Message[this]; set => fields.Message[this] = value; }

    [DisplayName("Status"), Size(20), NotNull]
    public NotificationStatus? Status { get => fields.Status[this]; set => fields.Status[this] = value; }

    [DisplayName("Sent On")]
    public DateTime? SentOn { get => fields.SentOn[this]; set => fields.SentOn[this] = value; }

    [DisplayName("Created On"), NotNull]
    public DateTime? CreatedOn { get => fields.CreatedOn[this]; set => fields.CreatedOn[this] = value; }

    [DisplayName("Request Customer Name"), Origin(jRequest, nameof(Request.RequestRow.CustomerName))]
    public string RequestCustomerName { get => fields.RequestCustomerName[this]; set => fields.RequestCustomerName[this] = value; }

    [DisplayName("To User Username"), Origin(jToUser, nameof(Administration.UserRow.Username))]
    public string ToUserUsername { get => fields.ToUserUsername[this]; set => fields.ToUserUsername[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field Id;
        public GuidField NotificationId;
        public StringField EventType;
        public Int32Field RequestId;
        public Int32Field ToUserId;
        public StringField Channel;
        public StringField Message;
        public EnumField<NotificationStatus> Status;
        public DateTimeField SentOn;
        public DateTimeField CreatedOn;

        public StringField RequestCustomerName;
        public StringField ToUserUsername;

    }
}