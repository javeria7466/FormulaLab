using FormulaLabVSO.Modules.WorkOrder.WorkOrder;

namespace FormulaLabVSO.WorkOrder;

[ConnectionKey("Default"), Module("WorkOrder"), TableName("WorkOrder")]
[DisplayName("Work Order"), InstanceName("Work Order")]
[ReadPermission("WorkOrder:General")]
[ModifyPermission("WorkOrder:General")]
[ServiceLookupPermission("WorkOrder:General")]
public sealed class WorkOrderRow : Row<WorkOrderRow.RowFields>, IIdRow
{
    const string jRequest = nameof(jRequest);
    const string jFormula = nameof(jFormula);
    const string jAssignedToUser = nameof(jAssignedToUser);

    [DisplayName("Id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayName("Work Order Id"), Insertable(false), Updatable(false)]
    public Guid? WorkOrderId { get => fields.WorkOrderId[this]; set => fields.WorkOrderId[this] = value; }

    [DisplayName("Request"), NotNull, ForeignKey(typeof(Request.RequestRow)), LeftJoin(jRequest), TextualField(nameof(RequestCustomerName))]
    [ServiceLookupEditor(typeof(Request.RequestRow), Service = "Request/Request/List")]
    public int? RequestId { get => fields.RequestId[this]; set => fields.RequestId[this] = value; }

    [DisplayName("Formula"), NotNull, ForeignKey(typeof(Formula.FormulaRow)), LeftJoin(jFormula), TextualField(nameof(FormulaName))]
    [ServiceLookupEditor(typeof(Formula.FormulaRow), Service = "Formula/Formula/List")]
    public int? FormulaId { get => fields.FormulaId[this]; set => fields.FormulaId[this] = value; }

    [DisplayName("Requested Volume Ml"), Size(10), Scale(2), NotNull]
    public decimal? RequestedVolumeMl { get => fields.RequestedVolumeMl[this]; set => fields.RequestedVolumeMl[this] = value; }

    [DisplayName("Assigned To User"), ForeignKey(typeof(Administration.UserRow)), LeftJoin(jAssignedToUser)]
    [TextualField(nameof(AssignedToUserUsername)), LookupEditor(typeof(Administration.UserRow), Async = true)]
    public int? AssignedToUserId { get => fields.AssignedToUserId[this]; set => fields.AssignedToUserId[this] = value; }

    [DisplayName("Status"), Size(30), NotNull, QuickSearch, NameProperty]
    public WorkOrderStatus? Status { get => fields.Status[this]; set => fields.Status[this] = value; }

    [DisplayName("Created On"), Insertable(false), Updatable(false)]
    public DateTime? CreatedOn { get => fields.CreatedOn[this]; set => fields.CreatedOn[this] = value; }

    [DisplayName("Request Customer Name"), Origin(jRequest, nameof(Request.RequestRow.CustomerName))]
    public string RequestCustomerName { get => fields.RequestCustomerName[this]; set => fields.RequestCustomerName[this] = value; }

    [DisplayName("Formula Formula Name"), Origin(jFormula, nameof(Formula.FormulaRow.FormulaName))]
    public string FormulaName { get => fields.FormulaName[this]; set => fields.FormulaName[this] = value; }

    [DisplayName("Assigned To User Username"), Origin(jAssignedToUser, nameof(Administration.UserRow.Username))]
    public string AssignedToUserUsername { get => fields.AssignedToUserUsername[this]; set => fields.AssignedToUserUsername[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field Id;
        public GuidField WorkOrderId;
        public Int32Field RequestId;
        public Int32Field FormulaId;
        public DecimalField RequestedVolumeMl;
        public Int32Field AssignedToUserId;

        public EnumField<WorkOrderStatus> Status;
        public DateTimeField CreatedOn;

        public StringField RequestCustomerName;
        public StringField FormulaName;
        public StringField AssignedToUserUsername;

    }
}