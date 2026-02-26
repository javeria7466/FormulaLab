namespace FormulaLabVSO.WorkOrder;

[ConnectionKey("Default"), Module("WorkOrder"), TableName("WorkOrderLine")]
[DisplayName("Work Order Line"), InstanceName("Work Order Line")]
[ReadPermission("WorkOrderLine:General")]
[ModifyPermission("WorkOrderLine:General")]
[ServiceLookupPermission("WorkOrderLine:General")]
public sealed class WorkOrderLineRow : Row<WorkOrderLineRow.RowFields>, IIdRow, INameRow
{
    const string jWorkOrder = nameof(jWorkOrder);
    const string jFormulaLine = nameof(jFormulaLine);
    const string jIngredientCodeMap = nameof(jIngredientCodeMap);
    const string jPouredByUser = nameof(jPouredByUser);

    [DisplayName("Id"), Identity, IdProperty]
    public int? Id { get => fields.Id[this]; set => fields.Id[this] = value; }

    [DisplayName("Work Order Line Id"), NotNull]
    public Guid? WorkOrderLineId { get => fields.WorkOrderLineId[this]; set => fields.WorkOrderLineId[this] = value; }

    [DisplayName("Work Order"), NotNull, ForeignKey("WorkOrder", "Id"), LeftJoin(jWorkOrder)]
    public int? WorkOrderId { get => fields.WorkOrderId[this]; set => fields.WorkOrderId[this] = value; }

    [DisplayName("Formula Line"), ForeignKey(typeof(Formula.FormulaLineRow)), LeftJoin(jFormulaLine)]
    [TextualField(nameof(FormulaLineNoteType))]
    [ServiceLookupEditor(typeof(Formula.FormulaLineRow), Service = "Formula/FormulaLine/List")]
    public int? FormulaLineId { get => fields.FormulaLineId[this]; set => fields.FormulaLineId[this] = value; }

    [DisplayName("Ingredient Code Map"), NotNull, ForeignKey(typeof(Ingredient.IngredientCodeMapRow)), LeftJoin(jIngredientCodeMap)]
    [TextualField(nameof(IngredientCodeMapIngredientCode))]
    [ServiceLookupEditor(typeof(Ingredient.IngredientCodeMapRow), Service = "Ingredient/IngredientCodeMap/List")]
    public int? IngredientCodeMapId { get => fields.IngredientCodeMapId[this]; set => fields.IngredientCodeMapId[this] = value; }

    [DisplayName("Qty Ml Scaled"), Size(10), Scale(2), NotNull]
    public decimal? QtyMlScaled { get => fields.QtyMlScaled[this]; set => fields.QtyMlScaled[this] = value; }

    [DisplayName("Stock Id Used"), Size(50), QuickSearch, NameProperty]
    public string StockIdUsed { get => fields.StockIdUsed[this]; set => fields.StockIdUsed[this] = value; }

    [DisplayName("Poured By User"), ForeignKey(typeof(Administration.UserRow)), LeftJoin(jPouredByUser)]
    [TextualField(nameof(PouredByUserUsername)), LookupEditor(typeof(Administration.UserRow), Async = true)]
    public int? PouredByUserId { get => fields.PouredByUserId[this]; set => fields.PouredByUserId[this] = value; }

    [DisplayName("Poured On"), NotNull]
    public DateTime? PouredOn { get => fields.PouredOn[this]; set => fields.PouredOn[this] = value; }

    [DisplayName("Work Order Status"), Size(30), NotNull]
    public string WorkOrderStatus { get => fields.WorkOrderStatus[this]; set => fields.WorkOrderStatus[this] = value; }

    [DisplayName("Formula Line Note Type"), Origin(jFormulaLine, nameof(Formula.FormulaLineRow.NoteType))]
    public string FormulaLineNoteType { get => fields.FormulaLineNoteType[this]; set => fields.FormulaLineNoteType[this] = value; }

    [DisplayName("Ingredient Code Map Ingredient Code")]
    [Origin(jIngredientCodeMap, nameof(Ingredient.IngredientCodeMapRow.IngredientCode))]
    public string IngredientCodeMapIngredientCode { get => fields.IngredientCodeMapIngredientCode[this]; set => fields.IngredientCodeMapIngredientCode[this] = value; }

    [DisplayName("Poured By User Username"), Origin(jPouredByUser, nameof(Administration.UserRow.Username))]
    public string PouredByUserUsername { get => fields.PouredByUserUsername[this]; set => fields.PouredByUserUsername[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field Id;
        public GuidField WorkOrderLineId;
        public Int32Field WorkOrderId;
        public Int32Field FormulaLineId;
        public Int32Field IngredientCodeMapId;
        public DecimalField QtyMlScaled;
        public StringField StockIdUsed;
        public Int32Field PouredByUserId;
        public DateTimeField PouredOn;
        public StringField WorkOrderStatus;

        public StringField FormulaLineNoteType;
        public StringField IngredientCodeMapIngredientCode;
        public StringField PouredByUserUsername;
    }
}