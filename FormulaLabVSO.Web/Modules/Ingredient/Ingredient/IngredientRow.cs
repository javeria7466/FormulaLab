//using Serene2.Administration;
using FormulaLabVSO.Administration;
using Serenity.Data.Mapping;

namespace FormulaLabVSO.Ingredient;

[ConnectionKey("Default"), Module("Ingredient"), TableName("Ingredient")]
[DisplayName("Ingredient"), InstanceName("Ingredient")]
[ReadPermission("Ingredient:General")]
[ModifyPermission("Ingredient:General")]
[ServiceLookupPermission("Ingredient:General")]
public sealed class IngredientRow : Row<IngredientRow.RowFields>, IIdRow, INameRow
{
    const string jCreatedByUser = nameof(jCreatedByUser);


    [DisplayName("Id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayName("Ingredient Id"), NotNull, Insertable(false), Updatable(false)]
    public Guid? IngredientId { get => fields.IngredientId[this]; set => fields.IngredientId[this] = value; }

    [DisplayName("Ingredient Name"), Size(200), NotNull, QuickSearch, NameProperty]
    public string IngredientName { get => fields.IngredientName[this]; set => fields.IngredientName[this] = value; }

    [DisplayName("Cas Number"), Column("CASNumber"), Size(50)]
    public string CasNumber { get => fields.CasNumber[this]; set => fields.CasNumber[this] = value; }

    [DisplayName("Family"), Size(100)]
    public string Family { get => fields.Family[this]; set => fields.Family[this] = value; }

    [DisplayName("Sub Family"), Size(100)]
    public string SubFamily { get => fields.SubFamily[this]; set => fields.SubFamily[this] = value; }

    [DisplayName("Origin"), Size(100)]
    public string Origin { get => fields.Origin[this]; set => fields.Origin[this] = value; }

    [DisplayName("Supplier Name"), Size(200)]
    public string SupplierName { get => fields.SupplierName[this]; set => fields.SupplierName[this] = value; }

    [DisplayName("Ingredient Type"), Size(100)]
    public string IngredientType { get => fields.IngredientType[this]; set => fields.IngredientType[this] = value; }

    [DisplayName("Is Active"), NotNull]
    public bool? IsActive { get => fields.IsActive[this]; set => fields.IsActive[this] = value; }

    [DisplayName("Created On"), NotNull, Insertable(false), Updatable(false)]
    public DateTime? CreatedOn { get => fields.CreatedOn[this]; set => fields.CreatedOn[this] = value; }
    [DisplayName("Created By User Id"),
 ForeignKey(typeof(UserRow)), LeftJoin(jCreatedByUser),
 Insertable(false), Updatable(false)]
    public int? CreatedByUserId
    {
        get => fields.CreatedByUserId[this];
        set => fields.CreatedByUserId[this] = value;
    }

    [DisplayName("Created By"),
     Origin(jCreatedByUser, nameof(UserRow.DisplayName))]
    public string CreatedByUserDisplayName
    {
        get => fields.CreatedByUserDisplayName[this];
        set => fields.CreatedByUserDisplayName[this] = value;
    }

    public class RowFields : RowFieldsBase
    {
        public Int32Field Id;
        public GuidField IngredientId;
        public StringField IngredientName;
        public StringField CasNumber;
        public StringField Family;
        public StringField SubFamily;
        public StringField Origin;
        public StringField SupplierName;
        public StringField IngredientType;
        public BooleanField IsActive;
        public DateTimeField CreatedOn;
        public Int32Field CreatedByUserId;
        public StringField CreatedByUserDisplayName;


    }
}