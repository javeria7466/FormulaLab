namespace FormulaLabVSO.Ingredient;

[ConnectionKey("Default"), Module("Ingredient"), TableName("Family")]
[DisplayName("Family"), InstanceName("Family")]
[ReadPermission("Family:General")]
[ModifyPermission("Family:General")]
[ServiceLookupPermission("Family:General")]
[LookupScript("Ingredient.Family")]
public sealed class FamilyRow : Row<FamilyRow.RowFields>, IIdRow, INameRow
{
    [DisplayName("Id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayName("Family Id"), Insertable(false), Updatable(false)]
    public Guid? FamilyId { get => fields.FamilyId[this]; set => fields.FamilyId[this] = value; }

    [DisplayName("Family Name"), Size(200), NotNull, QuickSearch, NameProperty]
    public string FamilyName { get => fields.FamilyName[this]; set => fields.FamilyName[this] = value; }

    [DisplayName("Is Active"), NotNull]
    public bool? IsActive { get => fields.IsActive[this]; set => fields.IsActive[this] = value; }

    [DisplayName("Created On"), Insertable(false), Updatable(false)]
    public DateTime? CreatedOn { get => fields.CreatedOn[this]; set => fields.CreatedOn[this] = value; }


    public class RowFields : RowFieldsBase
    {
        public Int32Field Id;
        public GuidField FamilyId;
        public StringField FamilyName;
        public BooleanField IsActive;
        public DateTimeField CreatedOn;

       
    }
}