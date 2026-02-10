namespace FormulaLabVSO.IngredientStock;

[ConnectionKey("Default"), Module("IngredientStock"), TableName("IngredientStock")]
[DisplayName("Ingredient Stock"), InstanceName("Ingredient Stock")]
[ReadPermission("IngredientStock:General")]
[ModifyPermission("IngredientStock:General")]
[ServiceLookupPermission("IngredientStock:General")]
public sealed class IngredientStockRow : Row<IngredientStockRow.RowFields>, IIdRow, INameRow
{
    const string jIngredient = nameof(jIngredient);

    [DisplayName("Stock Id"), Identity, IdProperty]
    public int? StockId { get => fields.StockId[this]; set => fields.StockId[this] = value; }

    [DisplayName("Ingredient"), NotNull, ForeignKey(typeof(Ingredient.IngredientRow)), LeftJoin(jIngredient)]
    [TextualField(nameof(IngredientName))]
    [ServiceLookupEditor(typeof(Ingredient.IngredientRow), Service = "Ingredient/Ingredient/List")]
    public int? IngredientId { get => fields.IngredientId[this]; set => fields.IngredientId[this] = value; }

    [DisplayName("Ingredient Code"), Size(30), NotNull, QuickSearch, NameProperty, Insertable(false), Updatable(false)]
    public string IngredientCode { get => fields.IngredientCode[this]; set => fields.IngredientCode[this] = value; }

    [DisplayName("Barcode"), Size(50)]
    public string Barcode { get => fields.Barcode[this]; set => fields.Barcode[this] = value; }

    [DisplayName("Batch No"), Size(50), NotNull, Insertable(false), Updatable(false)]
    public string BatchNo { get => fields.BatchNo[this]; set => fields.BatchNo[this] = value; }

    [DisplayName("Location"), Size(100), NotNull]
    public string Location { get => fields.Location[this]; set => fields.Location[this] = value; }

    [DisplayName("Qty On Hand"), Size(12), Scale(3), NotNull]
    public decimal? QtyOnHand { get => fields.QtyOnHand[this]; set => fields.QtyOnHand[this] = value; }

    [DisplayName("Uo M"), Size(10), NotNull]
    public string UoM { get => fields.UoM[this]; set => fields.UoM[this] = value; }

    [DisplayName("Real Cost Per Kg"), Size(12), Scale(2), NotNull]
    public decimal? RealCostPerKg { get => fields.RealCostPerKg[this]; set => fields.RealCostPerKg[this] = value; }

    [DisplayName("Internal Cost Per Kg"), Size(12), Scale(2), NotNull]
    public decimal? InternalCostPerKg { get => fields.InternalCostPerKg[this]; set => fields.InternalCostPerKg[this] = value; }

    [DisplayName("Received Date"), NotNull, Insertable(false), Updatable(false)]
    public DateTime? ReceivedDate { get => fields.ReceivedDate[this]; set => fields.ReceivedDate[this] = value; }

    [DisplayName("Expiry Date")]
    public DateTime? ExpiryDate { get => fields.ExpiryDate[this]; set => fields.ExpiryDate[this] = value; }

    [DisplayName("Ingredient Name"), Origin(jIngredient, nameof(Ingredient.IngredientRow.IngredientName))]
    public string IngredientName { get => fields.IngredientName[this]; set => fields.IngredientName[this] = value; }

    public class RowFields : RowFieldsBase
    {
        public Int32Field StockId;
        public Int32Field IngredientId;
        public StringField IngredientCode;
        public StringField Barcode;
        public StringField BatchNo;
        public StringField Location;
        public DecimalField QtyOnHand;
        public StringField UoM;
        public DecimalField RealCostPerKg;
        public DecimalField InternalCostPerKg;
        public DateTimeField ReceivedDate;
        public DateTimeField ExpiryDate;

        public StringField IngredientName;
    }
}