using Dapper;
using Serenity.Services;
using System.Text.RegularExpressions;
using MyRow = FormulaLabVSO.IngredientCodeMap.IngredientCodeMapRow;

namespace FormulaLabVSO.IngredientCodeMap;

public interface IIngredientCodeMapSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class IngredientCodeMapSaveHandler(IRequestContext context)
    : SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
      IIngredientCodeMapSaveHandler
{
    protected override void BeforeSave()
    {
        base.BeforeSave();

        if (!IsCreate)
            return;

        // 1) Friendly validation: prevent mapping same Ingredient twice
        var alreadyMapped = Connection.QueryFirstOrDefault<int>(@"
            SELECT TOP 1 1
            FROM IngredientCodeMap
            WHERE IngredientId = @IngredientId
        ", new { IngredientId = Row.IngredientId });

        if (alreadyMapped == 1)
            throw new ValidationError("IngredientId", "This ingredient already has a code.");

        // 2) Auto-generate code with retry (avoid collisions)
        Row.IngredientCode = GenerateUniqueIngredientCodeWithRetry();
    }

    private string GenerateUniqueIngredientCodeWithRetry()
    {
        // Try a few times in case of concurrency/collisions
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var code = GenerateNextIngredientCode();

            var exists = Connection.QueryFirstOrDefault<int>(@"
                SELECT TOP 1 1
                FROM IngredientCodeMap
                WHERE IngredientCode = @Code
            ", new { Code = code });

            if (exists != 1)
                return code;
        }

        // Friendly message instead of ugly SQL exception
        throw new ValidationError("IngredientCode",
            "Could not generate a unique code. Please try again.");
    }

    private string GenerateNextIngredientCode()
    {
        // ING-000001, ING-000002, ...
        var maxCode = Connection.QueryFirstOrDefault<string>(@"
            SELECT MAX(IngredientCode)
            FROM IngredientCodeMap
            WHERE IngredientCode LIKE 'ING-%'
        ");

        var nextNumber = 1;

        if (!string.IsNullOrWhiteSpace(maxCode))
        {
            var match = Regex.Match(maxCode, @"^ING-(\d+)$");
            if (match.Success && int.TryParse(match.Groups[1].Value, out var n))
                nextNumber = n + 1;
        }

        return $"ING-{nextNumber:000000}";
    }
}
