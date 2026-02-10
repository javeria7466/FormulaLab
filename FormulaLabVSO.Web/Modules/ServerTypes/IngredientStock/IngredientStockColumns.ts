import { ColumnsBase, fieldsProxy } from "@serenity-is/corelib";
import { Column } from "@serenity-is/sleekgrid";
import { IngredientStockRow } from "./IngredientStockRow";

export interface IngredientStockColumns {
    StockId: Column<IngredientStockRow>;
    IngredientName: Column<IngredientStockRow>;
    IngredientCode: Column<IngredientStockRow>;
    Barcode: Column<IngredientStockRow>;
    BatchNo: Column<IngredientStockRow>;
    Location: Column<IngredientStockRow>;
    QtyOnHand: Column<IngredientStockRow>;
    UoM: Column<IngredientStockRow>;
    RealCostPerKg: Column<IngredientStockRow>;
    InternalCostPerKg: Column<IngredientStockRow>;
    ReceivedDate: Column<IngredientStockRow>;
    ExpiryDate: Column<IngredientStockRow>;
}

export class IngredientStockColumns extends ColumnsBase<IngredientStockRow> {
    static readonly columnsKey = 'IngredientStock.IngredientStock';
    static readonly Fields = fieldsProxy<IngredientStockColumns>();
}