using Serenity.ComponentModel;

namespace FormulaLabVSO.Modules.Ingredient.IngredientCodeMap;

public class IngredientCodeMapEditorAttribute : CustomEditorAttribute
{
    public const string Key = "FormulaLabVSO.Ingredient.IngredientCodeMapEditor";

    public IngredientCodeMapEditorAttribute() : base(Key) { }
}