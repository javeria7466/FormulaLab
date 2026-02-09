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

        if (IsCreate)
        {
            Row.IngredientCode = GenerateNextIngredientCode();
        }
    }

    private string GenerateNextIngredientCode()
    {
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
