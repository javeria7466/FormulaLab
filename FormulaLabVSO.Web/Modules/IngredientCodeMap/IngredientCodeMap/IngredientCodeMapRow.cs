namespace FormulaLabVSO.IngredientCodeMap;

[ConnectionKey("Default"), Module("IngredientCodeMap"), TableName("IngredientCodeMap")]
[DisplayName("Ingredient Code Map"), InstanceName("Ingredient Code Map")]
[ReadPermission("IngredientCodeMap:General")]
[ModifyPermission("IngredientCodeMap:General")]
[ServiceLookupPermission("IngredientCodeMap:General")]
public sealed class IngredientCodeMapRow : Row<IngredientCodeMapRow.RowFields>, IIdRow, INameRow
{
    const string jIngredient = nameof(jIngredient);

    [DisplayName("Code Map Id"), Identity, IdProperty]
    public int? CodeMapId { get => fields.CodeMapId[this]; set => fields.CodeMapId[this] = value; }

    [DisplayName("Ingredient Code"), Size(30), NotNull, QuickSearch, NameProperty, Insertable(false), Updatable(false)]
    public string IngredientCode { get => fields.IngredientCode[this]; set => fields.IngredientCode[this] = value; }

    [DisplayName("Ingredient"), NotNull, ForeignKey(typeof(Ingredient.IngredientRow)), LeftJoin(jIngredient)]
    [TextualField(nameof(IngredientName))]
    [ServiceLookupEditor(typeof(Ingredient.IngredientRow), Service = "Ingredient/Ingredient/List")]
    public int? IngredientId { get => fields.IngredientId[this]; set => fields.IngredientId[this] = value; }

    [DisplayName("Is Active"), NotNull]
    public bool? IsActive { get => fields.IsActive[this]; set => fields.IsActive[this] = value; }

    [DisplayName("Created On"), NotNull, Insertable(false), Updatable(false)]
    public DateTime? CreatedOn { get => fields.CreatedOn[this]; set => fields.CreatedOn[this] = value; }

    [DisplayName("Ingredient Ingredient Name"), Origin(jIngredient, nameof(Ingredient.IngredientRow.IngredientName))]
    public string IngredientName { get => fields.IngredientName[this]; set => fields.IngredientName[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field CodeMapId;
        public StringField IngredientCode;
        public Int32Field IngredientId;
        public BooleanField IsActive;
        public DateTimeField CreatedOn;

        public StringField IngredientName;
    }
}