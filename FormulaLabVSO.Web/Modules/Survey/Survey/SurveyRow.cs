using FormulaLabVSO.Modules.Survey.Survey;

namespace FormulaLabVSO.Survey;

[ConnectionKey("Default"), Module("Survey"), TableName("Survey")]
[DisplayName("Survey"), InstanceName("Survey")]
[ReadPermission("Survey")]
[ModifyPermission("Survey")]
[ServiceLookupPermission("Survey")]
public sealed class SurveyRow : Row<SurveyRow.RowFields>, IIdRow, INameRow
{
    const string jRequest = nameof(jRequest);
    const string jFormula = nameof(jFormula);
    const string jCreatedByUser = nameof(jCreatedByUser);

    [DisplayName("Id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayName("Survey Id"), Insertable(false), Updatable(false)]
    public Guid? SurveyId { get => fields.SurveyId[this]; set => fields.SurveyId[this] = value; }

    [DisplayName("Request"), NotNull, ForeignKey(typeof(Request.RequestRow)), LeftJoin(jRequest), TextualField(nameof(RequestCustomerName))]
    [ServiceLookupEditor(typeof(Request.RequestRow), Service = "Request/Request/List")]
    public int? RequestId { get => fields.RequestId[this]; set => fields.RequestId[this] = value; }


    [DisplayName("Formula"), ForeignKey(typeof(Formula.FormulaRow)), LeftJoin(jFormula), TextualField(nameof(FormulaName))]
    [ServiceLookupEditor(typeof(Formula.FormulaRow), Service = "Formula/Formula/List")]
    public int? FormulaId { get => fields.FormulaId[this]; set => fields.FormulaId[this] = value; }

    [DisplayName("Survey Url Token"), Size(80), Insertable(false), Updatable(false), Unique, NameProperty]
    public string SurveyUrlToken { get => fields.SurveyUrlToken[this]; set => fields.SurveyUrlToken[this] = value; }

    [DisplayName("Notes To Disclose")]
    public string NotesToDisclose { get => fields.NotesToDisclose[this]; set => fields.NotesToDisclose[this] = value; }

    [DisplayName("Status"), Size(20), NotNull]
    public SurveyStatus? Status { get => fields.Status[this]; set => fields.Status[this] = value; }

    [DisplayName("Sent On")]
    public DateTime? SentOn { get => fields.SentOn[this]; set => fields.SentOn[this] = value; }

    [DisplayName("Created By User"), Insertable(false), Updatable(false), ForeignKey(typeof(Administration.UserRow)), LeftJoin(jCreatedByUser)]
    [TextualField(nameof(CreatedByUserUsername))]
    public int? CreatedByUserId { get => fields.CreatedByUserId[this]; set => fields.CreatedByUserId[this] = value; }

    [DisplayName("Created On"), Insertable(false), Updatable(false)]
    public DateTime? CreatedOn { get => fields.CreatedOn[this]; set => fields.CreatedOn[this] = value; }

    [DisplayName("Request Customer Name"), Origin(jRequest, nameof(Request.RequestRow.CustomerName))]
    public string RequestCustomerName { get => fields.RequestCustomerName[this]; set => fields.RequestCustomerName[this] = value; }

    [DisplayName("Formula Formula Name"), Origin(jFormula, nameof(Formula.FormulaRow.FormulaName))]
    public string FormulaName { get => fields.FormulaName[this]; set => fields.FormulaName[this] = value; }

    [DisplayName("Created By User Username"), Origin(jCreatedByUser, nameof(Administration.UserRow.Username))]
    public string CreatedByUserUsername { get => fields.CreatedByUserUsername[this]; set => fields.CreatedByUserUsername[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field Id;
        public GuidField SurveyId;
        public Int32Field RequestId;
        public Int32Field FormulaId;
        public StringField SurveyUrlToken;
        public StringField NotesToDisclose;

        public EnumField<SurveyStatus> Status;


        public DateTimeField SentOn;
        public Int32Field CreatedByUserId;
        public DateTimeField CreatedOn;

        public StringField RequestCustomerName;
        public StringField FormulaName;
        public StringField CreatedByUserUsername;

    }
}