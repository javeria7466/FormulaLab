using Dapper;
using MyRow = FormulaLabVSO.Ingredient.IngredientCodeMapRow;

namespace FormulaLabVSO.Ingredient;

public interface IIngredientCodeMapSaveHandler : ISaveHandler<MyRow, SaveRequest<MyRow>, SaveResponse> { }

public class IngredientCodeMapSaveHandler(IRequestContext context) :
    SaveRequestHandler<MyRow, SaveRequest<MyRow>, SaveResponse>(context),
    IIngredientCodeMapSaveHandler
{
    protected override void BeforeSave()
    {
        base.BeforeSave();

        // Only run for new records
        if (!IsCreate)
            return;

        // 1) Prevent mapping the same Ingredient twice
        var alreadyMapped = Connection.QueryFirstOrDefault<int>(@"
            SELECT TOP 1 1
            FROM IngredientCodeMap
            WHERE IngredientId = @IngredientId
        ", new { IngredientId = Row.IngredientId });

        if (alreadyMapped == 1)
            throw new ValidationError("IngredientId", "This ingredient already has a code.");

        // 2) Generate a unique IngredientCode with retry
        Row.IngredientCode = GenerateUniqueIngredientCodeWithRetry();
    }

    private string GenerateUniqueIngredientCodeWithRetry()
    {
        // Try a few times to avoid collisions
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

        throw new ValidationError("IngredientCode",
            "Could not generate a unique ingredient code. Please try again.");
    }

    private string GenerateNextIngredientCode()
    {
        // Format: ING-000001, ING-000002, etc.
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

