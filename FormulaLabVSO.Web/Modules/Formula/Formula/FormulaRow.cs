using FormulaLabVSO.Modules.Formula.Formula;
using System.Collections.Generic;

namespace FormulaLabVSO.Formula;

[ConnectionKey("Default"), Module("Formula"), TableName("Formula")]
[DisplayName("Formula"), InstanceName("Formula")]
[ReadPermission("Formula:General")]
[ModifyPermission("Formula:General")]
[ServiceLookupPermission("Formula:General")]
public sealed class FormulaRow : Row<FormulaRow.RowFields>, IIdRow, INameRow
{
    const string jRequest = nameof(jRequest);
    const string jCreatedByUser = nameof(jCreatedByUser);

    [DisplayName("Id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayName("Formula Id"), Insertable(false), Updatable(false)]
    public Guid? FormulaId { get => fields.FormulaId[this]; set => fields.FormulaId[this] = value; }

    [DisplayName("Request"), NotNull, ForeignKey("Request", "Id"), LeftJoin(jRequest), TextualField(nameof(RequestCustomerName))]
    //[DisplayName("Request"), NotNull, ForeignKey(typeof(Request.RequestRow)), LeftJoin(jRequest), TextualField(nameof(RequestCustomerName))]
    [ServiceLookupEditor(typeof(Request.RequestRow), Service = "Request/Request/List")]
    public int? RequestId { get => fields.RequestId[this]; set => fields.RequestId[this] = value; }

    [DisplayName("Version No"), NotNull]
    public int? VersionNo { get => fields.VersionNo[this]; set => fields.VersionNo[this] = value; }

    [DisplayName("Formula Name"), Size(200), QuickSearch, NameProperty]
    public string FormulaName { get => fields.FormulaName[this]; set => fields.FormulaName[this] = value; }

    [DisplayName("Created By User"), Insertable(false), Updatable(false), ForeignKey(typeof(Administration.UserRow)), LeftJoin(jCreatedByUser)]
    [TextualField(nameof(CreatedByUserUsername))]
    public int? CreatedByUserId { get => fields.CreatedByUserId[this]; set => fields.CreatedByUserId[this] = value; }

    [DisplayName("Status"), NotNull]
    public FormulaStatus? Status { get => fields.Status[this]; set => fields.Status[this] = value; }

    [DisplayName("Created On"), Insertable(false), Updatable(false)]
    public DateTime? CreatedOn { get => fields.CreatedOn[this]; set => fields.CreatedOn[this] = value; }

    [DisplayName("Updated On"), Insertable(false), Updatable(false)]
    public DateTime? UpdatedOn { get => fields.UpdatedOn[this]; set => fields.UpdatedOn[this] = value; }

    [DisplayName("Request Customer Name"), Expression($"{jRequest}.[CustomerName]")]
    public string RequestCustomerName { get => fields.RequestCustomerName[this]; set => fields.RequestCustomerName[this] = value; }

    [DisplayName("Created By User Username"), Origin(jCreatedByUser, nameof(Administration.UserRow.Username))]
    public string CreatedByUserUsername { get => fields.CreatedByUserUsername[this]; set => fields.CreatedByUserUsername[this] = value; }

    [DisplayName("Formula Lines"), MasterDetailRelation(foreignKey: "FormulaId"), NotMapped]
    public List<FormulaLineRow> LineList { get => fields.LineList[this]; set => fields.LineList[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field Id;
        public GuidField FormulaId;
        public Int32Field RequestId;
        public Int32Field VersionNo;
        public StringField FormulaName;
        public Int32Field CreatedByUserId;
        public EnumField<FormulaStatus> Status;
        public DateTimeField CreatedOn;
        public DateTimeField UpdatedOn;

        public StringField RequestCustomerName;
        public StringField CreatedByUserUsername;
        public RowListField<FormulaLineRow> LineList;
    }
}