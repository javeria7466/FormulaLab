using Serenity.Services;
using Dapper;
using Serenity.Data;
using MyRow = FormulaLabVSO.IngredientStock.IngredientStockRow;

namespace FormulaLabVSO.IngredientStock;

public interface IIngredientStockSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class IngredientStockSaveHandler(IRequestContext context)
    : SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
      IIngredientStockSaveHandler
{
    protected override void BeforeSave()
    {
        base.BeforeSave();

        if (!Row.IngredientId.HasValue)
            return;

        // 1) Require active CodeMap
        var code = Connection.QueryFirstOrDefault<string>(@"
            SELECT IngredientCode
            FROM IngredientCodeMap
            WHERE IngredientId = @IngredientId AND IsActive = 1
        ", new { IngredientId = Row.IngredientId.Value });

        if (string.IsNullOrWhiteSpace(code))
            throw new ValidationError("IngredientId",
                "This ingredient does not have an active Ingredient Code. Create IngredientCodeMap first.");

        Row.IngredientCode = code;

        // 2) On create: generate BatchNo
        if (IsCreate)
        {
            Row.BatchNo = GenerateNext("BATCH");
        }

        // 3) Barcode: auto if empty (user may override)
        if (string.IsNullOrWhiteSpace(Row.Barcode))
        {
            Row.Barcode = GenerateNext("BC");
        }
    }

    private string GenerateNext(string prefix)
    {
        // e.g. BATCH-20260210-0001, BC-20260210-0001
        var datePart = DateTime.UtcNow.ToString("yyyyMMdd");

        var maxValue = Connection.QueryFirstOrDefault<string>($@"
            SELECT MAX({(prefix == "BATCH" ? "BatchNo" : "Barcode")})
            FROM IngredientStock
            WHERE {(prefix == "BATCH" ? "BatchNo" : "Barcode")} LIKE @Pattern
        ", new { Pattern = $"{prefix}-{datePart}-%" });

        var next = 1;

        if (!string.IsNullOrWhiteSpace(maxValue))
        {
            var lastDash = maxValue.LastIndexOf('-');
            if (lastDash >= 0 && int.TryParse(maxValue[(lastDash + 1)..], out var n))
                next = n + 1;
        }

        return $"{prefix}-{datePart}-{next:0000}";
    }
}
