namespace FormulaLabVSO.FormulaLine;

[ConnectionKey("Default"), Module("FormulaLine"), TableName("FormulaLine")]
[DisplayName("Formula Line"), InstanceName("Formula Line")]
[ReadPermission("FormulaLine:General")]
[ModifyPermission("FormulaLine:General")]
[ServiceLookupPermission("FormulaLine:General")]
public sealed class FormulaLineRow : Row<FormulaLineRow.RowFields>, IIdRow, INameRow
{
    const string jFormula = nameof(jFormula);
    const string jIngredientCodeMap = nameof(jIngredientCodeMap);

    [DisplayName("Id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayName("Formula Line Id"), Insertable(false), Updatable(false)]
    public Guid? FormulaLineId { get => fields.FormulaLineId[this]; set => fields.FormulaLineId[this] = value; }

    [DisplayName("Formula"), NotNull, ForeignKey(typeof(Formula.FormulaRow)), LeftJoin(jFormula), TextualField(nameof(FormulaName))]
    [ServiceLookupEditor(typeof(Formula.FormulaRow), Service = "Formula/Formula/List")]
    public int? FormulaId { get => fields.FormulaId[this]; set => fields.FormulaId[this] = value; }

    [DisplayName("Ingredient Code Map"), NotNull, ForeignKey(typeof(IngredientCodeMap.IngredientCodeMapRow))]
    [LeftJoin(jIngredientCodeMap), TextualField(nameof(IngredientCodeMapIngredientCode))]
    [ServiceLookupEditor(typeof(IngredientCodeMap.IngredientCodeMapRow), Service = "IngredientCodeMap/IngredientCodeMap/List")]
    public int? IngredientCodeMapId { get => fields.IngredientCodeMapId[this]; set => fields.IngredientCodeMapId[this] = value; }

    [DisplayName("Qty For100ml"), Size(10), Scale(2), NotNull]
    public decimal? QtyFor100ml { get => fields.QtyFor100ml[this]; set => fields.QtyFor100ml[this] = value; }

    [DisplayName("Note Type"), Size(50), QuickSearch, NameProperty]
    public string NoteType { get => fields.NoteType[this]; set => fields.NoteType[this] = value; }

    [DisplayName("Line Order"), NotNull]
    public int? LineOrder { get => fields.LineOrder[this]; set => fields.LineOrder[this] = value; }

    [DisplayName("Formula Formula Name"), Origin(jFormula, nameof(Formula.FormulaRow.FormulaName))]
    public string FormulaName { get => fields.FormulaName[this]; set => fields.FormulaName[this] = value; }

    [DisplayName("Ingredient Code Map Ingredient Code")]
    [Origin(jIngredientCodeMap, nameof(IngredientCodeMap.IngredientCodeMapRow.IngredientCode))]
    public string IngredientCodeMapIngredientCode { get => fields.IngredientCodeMapIngredientCode[this]; set => fields.IngredientCodeMapIngredientCode[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field Id;
        public GuidField FormulaLineId;
        public Int32Field FormulaId;
        public Int32Field IngredientCodeMapId;
        public DecimalField QtyFor100ml;
        public StringField NoteType;
        public Int32Field LineOrder;

        public StringField FormulaName;
        public StringField IngredientCodeMapIngredientCode;
    }
}