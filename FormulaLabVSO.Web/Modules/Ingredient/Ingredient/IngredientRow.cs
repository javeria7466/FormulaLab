namespace FormulaLabVSO.Ingredient;

[ConnectionKey("Default"), Module("Ingredient"), TableName("Ingredient")]
[DisplayName("Ingredient"), InstanceName("Ingredient")]
[ReadPermission("Ingredient:General")]
[ModifyPermission("Ingredient:General")]
[ServiceLookupPermission("Ingredient:General")]
public sealed class IngredientRow : Row<IngredientRow.RowFields>, IIdRow, INameRow
{
    const string jFamily = nameof(jFamily);
    const string jSubFamily = nameof(jSubFamily);
    const string jCreatedByUser = nameof(jCreatedByUser);

    [DisplayName("Id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayName("Ingredient Id"), Insertable(false), Updatable(false)]
    public Guid? IngredientId { get => fields.IngredientId[this]; set => fields.IngredientId[this] = value; }

    [DisplayName("Ingredient Name"), Size(200), NotNull, QuickSearch, NameProperty]
    public string IngredientName { get => fields.IngredientName[this]; set => fields.IngredientName[this] = value; }

    [DisplayName("Cas Number"), Column("CASNumber"), Size(50)]
    public string CasNumber { get => fields.CasNumber[this]; set => fields.CasNumber[this] = value; }




    [DisplayName("Family"), NotNull, ForeignKey("Family", "Id"), LeftJoin(jFamily), TextualField(nameof(FamilyName))]
    //[DisplayName("Family"), NotNull, ForeignKey(typeof(FamilyRow)), LeftJoin("f"), LookupInclude]
    public int? FamilyId { get => fields.FamilyId[this]; set => fields.FamilyId[this] = value; }

    [DisplayName("Sub Family"), NotNull, ForeignKey("SubFamily", "Id"), LeftJoin(jSubFamily), TextualField(nameof(SubFamilyName))]
    //[DisplayName("Sub-Family"), NotNull, ForeignKey(typeof(SubFamilyRow)), LeftJoin("sf"), LookupInclude]
    [LookupEditor(typeof(SubFamilyRow), FilterField = "FamilyId", FilterValue = "FamilyId")]
    public int? SubFamilyId { get => fields.SubFamilyId[this]; set => fields.SubFamilyId[this] = value; }

    [DisplayName("Origin"), Size(100)]
    public string Origin { get => fields.Origin[this]; set => fields.Origin[this] = value; }

    [DisplayName("Supplier Name"), Size(200)]
    public string SupplierName { get => fields.SupplierName[this]; set => fields.SupplierName[this] = value; }

    [DisplayName("Ingredient Type"), Size(100)]
    public string IngredientType { get => fields.IngredientType[this]; set => fields.IngredientType[this] = value; }

    [DisplayName("Is Active"), NotNull]
    public bool? IsActive { get => fields.IsActive[this]; set => fields.IsActive[this] = value; }

    [DisplayName("Created On"), Insertable(false), Updatable(false)]
    public DateTime? CreatedOn { get => fields.CreatedOn[this]; set => fields.CreatedOn[this] = value; }

    [DisplayName("Created By User"), ForeignKey(typeof(Administration.UserRow)), LeftJoin(jCreatedByUser)]
    [TextualField(nameof(CreatedByUserUsername)), LookupEditor(typeof(Administration.UserRow), Async = true)]
    public int? CreatedByUserId { get => fields.CreatedByUserId[this]; set => fields.CreatedByUserId[this] = value; }

    // ... your other fields like Id, IngredientName, FamilyId, SubFamilyId, etc.

    [DisplayName("Family Name"), Expression($"{jFamily}.[FamilyName]")]
    public string FamilyName { get => fields.FamilyName[this]; set => fields.FamilyName[this] = value; }

    [DisplayName("Sub Family Name"), Expression($"{jSubFamily}.[SubFamilyName]")]
    public string SubFamilyName { get => fields.SubFamilyName[this]; set => fields.SubFamilyName[this] = value; }



    [DisplayName("Created By User"), Origin(jCreatedByUser, nameof(Administration.UserRow.Username))]
    public string CreatedByUserUsername { get => fields.CreatedByUserUsername[this]; set => fields.CreatedByUserUsername[this] = value; }
    [DisplayName("Stock List"), MasterDetailRelation(foreignKey: nameof(IngredientStockRow.IngredientId))]
    [MinSelectLevel(SelectLevel.Details)]
    public List<IngredientStockRow> StockList
    {
        get => fields.StockList[this];
        set => fields.StockList[this] = value;
    }
    [DisplayName("Code Map List"), MasterDetailRelation(foreignKey: nameof(IngredientCodeMapRow.IngredientId))]
    [MinSelectLevel(SelectLevel.Details)]
    public List<IngredientCodeMapRow> CodeMapList
    {
        get => fields.CodeMapList[this];
        set => fields.CodeMapList[this] = value;
    }
    public class RowFields : RowFieldsBase
    {
        public Int32Field Id;
        public GuidField IngredientId;
        public StringField IngredientName;
        public StringField CasNumber;
        public Int32Field FamilyId;
        public Int32Field SubFamilyId;
        public StringField Origin;
        public StringField SupplierName;
        public StringField IngredientType;
        public BooleanField IsActive;
        public DateTimeField CreatedOn;
        public Int32Field CreatedByUserId;

        public StringField FamilyName;
        public StringField SubFamilyName;
        public StringField CreatedByUserUsername;

        public RowListField<IngredientStockRow> StockList;
        public RowListField<IngredientCodeMapRow> CodeMapList;
    }
}