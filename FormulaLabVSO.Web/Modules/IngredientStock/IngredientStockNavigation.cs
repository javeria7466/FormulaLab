using Serenity.Navigation;
using MyPages = FormulaLabVSO.IngredientStock.Pages;

//  IngredientStock Group
[assembly: NavigationMenu(int.MaxValue, "IngredientStock", icon: "fa fa-boxes")]
[assembly: NavigationLink(int.MaxValue, "IngredientStock/Ingredient Stock", typeof(MyPages.IngredientStockPage), icon: "fa fa-boxes")]