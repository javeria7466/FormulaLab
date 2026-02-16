using Serenity.Navigation;
using MyPages = FormulaLabVSO.Ingredient.Pages;

//  Request Group
[assembly: NavigationMenu(int.MaxValue, "Ingredient", icon: "fa-leaf")]
[assembly: NavigationLink(int.MaxValue, "Ingredient/Ingredient", typeof(MyPages.IngredientPage), icon: "fa-leaf")]