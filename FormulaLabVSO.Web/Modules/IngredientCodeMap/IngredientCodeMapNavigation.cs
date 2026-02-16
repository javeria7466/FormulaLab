using Serenity.Navigation;
using MyPages = FormulaLabVSO.IngredientCodeMap.Pages;

//  IngredientCodeMap Group
[assembly: NavigationMenu(int.MaxValue, "IngredientCodeMap", icon: "fa-link")]
[assembly: NavigationLink(int.MaxValue, "IngredientCodeMap/Ingredient Code Map", typeof(MyPages.IngredientCodeMapPage), icon: "fa-link")]