namespace FormulaLabVSO.Ingredient;

[ConnectionKey("Default"), Module("Ingredient"), TableName("SubFamily")]
[DisplayName("Sub Family"), InstanceName("Sub Family")]
[ReadPermission("SubFamily")]
[ModifyPermission("SubFamily")]
[ServiceLookupPermission("SubFamily")]
[LookupScript("Ingredient.SubFamily")]
public sealed class SubFamilyRow : Row<SubFamilyRow.RowFields>, IIdRow, INameRow
{
    const string jFamily = "f";

    [DisplayName("Id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayName("Sub Family Id"), Insertable(false), Updatable(false)]
    public Guid? SubFamilyId { get => fields.SubFamilyId[this]; set => fields.SubFamilyId[this] = value; }

    [DisplayName("Family"), NotNull, ForeignKey(typeof(FamilyRow)), LeftJoin("f"), TextualField("FamilyName")]
    public int? FamilyId { get => fields.FamilyId[this]; set => fields.FamilyId[this] = value; }

    [DisplayName("Sub Family Name"), Size(200), NotNull, QuickSearch, NameProperty]
    public string SubFamilyName { get => fields.SubFamilyName[this]; set => fields.SubFamilyName[this] = value; }

    [DisplayName("Is Active"), NotNull, DefaultValue(true)]
    public bool? IsActive { get => fields.IsActive[this]; set => fields.IsActive[this] = value; }

    [DisplayName("Created On"), Insertable(false), Updatable(false)]
    public DateTime? CreatedOn { get => fields.CreatedOn[this]; set => fields.CreatedOn[this] = value; }



    [DisplayName("Family  Name"), Expression($"{jFamily}.[FamilyName]")]
    public string FamilyName { get => fields.FamilyName[this]; set => fields.FamilyName[this] = value; }


    public class RowFields : RowFieldsBase
    {
        public Int32Field Id;
        public GuidField SubFamilyId;
        public Int32Field FamilyId;
        public StringField SubFamilyName;
        public BooleanField IsActive;
        public DateTimeField CreatedOn;
      

        public StringField FamilyName;
    }
}