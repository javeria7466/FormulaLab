

namespace FormulaLabVSO.Feedback;

[ConnectionKey("Default"), Module("Feedback"), TableName("Feedback")]
[DisplayName("Feedback"), InstanceName("Feedback")]
[ReadPermission("Feedback:General")]
[ModifyPermission("Feedback:General")]
[ServiceLookupPermission("Feedback:General")]
public sealed class FeedbackRow : Row<FeedbackRow.RowFields>, IIdRow, INameRow
{
    const string jSurvey = nameof(jSurvey);
    const string jRequest = nameof(jRequest);

    [DisplayName("Id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayName("Feedback Id"), Insertable(false), Updatable(false)]
    public Guid? FeedbackId { get => fields.FeedbackId[this]; set => fields.FeedbackId[this] = value; }

    [DisplayName("Survey"), ForeignKey(typeof(Survey.SurveyRow)), LeftJoin(jSurvey), TextualField(nameof(SurveyUrlToken))]
    [ServiceLookupEditor(typeof(Survey.SurveyRow), Service = "Survey/Survey/List")]
    public int? SurveyId { get => fields.SurveyId[this]; set => fields.SurveyId[this] = value; }

    [DisplayName("Request"), NotNull, ForeignKey(typeof(Request.RequestRow)), LeftJoin(jRequest), TextualField(nameof(RequestCustomerName))]
    [ServiceLookupEditor(typeof(Request.RequestRow), Service = "Request/Request/List")]
    public int? RequestId { get => fields.RequestId[this]; set => fields.RequestId[this] = value; }

    [DisplayName("Submitted By"), Size(200), QuickSearch, NameProperty]
    public string SubmittedBy { get => fields.SubmittedBy[this]; set => fields.SubmittedBy[this] = value; }

    [DisplayName("Feedback Type"), Size(50), NotNull]
    public string FeedbackType { get => fields.FeedbackType[this]; set => fields.FeedbackType[this] = value; }

    [DisplayName("Feedback Text")]
    public string FeedbackText { get => fields.FeedbackText[this]; set => fields.FeedbackText[this] = value; }

    [DisplayName("Audio Url"), Size(500)]
    public string AudioUrl { get => fields.AudioUrl[this]; set => fields.AudioUrl[this] = value; }

    [DisplayName("Rating")]
    public int? Rating { get => fields.Rating[this]; set => fields.Rating[this] = value; }

    [DisplayName("Submitted On"), Insertable(false), Updatable(false)]
    public DateTime? SubmittedOn { get => fields.SubmittedOn[this]; set => fields.SubmittedOn[this] = value; }

    [DisplayName("Survey Survey Url Token"), Origin(jSurvey, nameof(Survey.SurveyRow.SurveyUrlToken))]
    public string SurveyUrlToken { get => fields.SurveyUrlToken[this]; set => fields.SurveyUrlToken[this] = value; }

    [DisplayName("Request Customer Name"), Origin(jRequest, nameof(Request.RequestRow.CustomerName))]
    public string RequestCustomerName { get => fields.RequestCustomerName[this]; set => fields.RequestCustomerName[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field Id;
        public GuidField FeedbackId;
        public Int32Field SurveyId;
        public Int32Field RequestId;
        public StringField SubmittedBy;
        public StringField FeedbackType;
        public StringField FeedbackText;
        public StringField AudioUrl;
        public Int32Field Rating;
        public DateTimeField SubmittedOn;

        public StringField SurveyUrlToken;
        public StringField RequestCustomerName;
    }
}