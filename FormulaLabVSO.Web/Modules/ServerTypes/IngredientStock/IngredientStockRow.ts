import { fieldsProxy } from "@serenity-is/corelib";

export interface IngredientStockRow {
    StockId?: number;
    IngredientId?: number;
    IngredientCode?: string;
    Barcode?: string;
    BatchNo?: string;
    Location?: string;
    QtyOnHand?: number;
    UoM?: string;
    RealCostPerKg?: number;
    InternalCostPerKg?: number;
    ReceivedDate?: string;
    ExpiryDate?: string;
    IngredientName?: string;
}

export abstract class IngredientStockRow {
    static readonly idProperty = 'StockId';
    static readonly nameProperty = 'IngredientCode';
    static readonly localTextPrefix = 'IngredientStock.IngredientStock';
    static readonly deletePermission = 'IngredientStock:General';
    static readonly insertPermission = 'IngredientStock:General';
    static readonly readPermission = 'IngredientStock:General';
    static readonly updatePermission = 'IngredientStock:General';

    static readonly Fields = fieldsProxy<IngredientStockRow>();
}