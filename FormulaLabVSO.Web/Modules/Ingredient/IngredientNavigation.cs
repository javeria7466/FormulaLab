using Serenity.Navigation;
using MyPages = FormulaLabVSO.Ingredient.Pages;


// Ingredient Management Group
[assembly: NavigationMenu(int.MaxValue, "Ingredient", icon: "fa-leaf")]
[assembly: NavigationLink(int.MaxValue, "Ingredient/Ingredient", typeof(MyPages.IngredientPage), icon: "fa-leaf")]
[assembly: NavigationLink(int.MaxValue, "Ingredient/Ingredient Code Map", typeof(MyPages.IngredientCodeMapPage), icon: "fa-link")]
[assembly: NavigationLink(int.MaxValue, "Ingredient/Ingredient Stock", typeof(MyPages.IngredientStockPage), icon: "fa fa-boxes")]
[assembly: NavigationLink(int.MaxValue, "Ingredient/Family", typeof(MyPages.FamilyPage), icon: "fa-sitemap")]
[assembly: NavigationLink(int.MaxValue, "Ingredient/Sub Family", typeof(MyPages.SubFamilyPage), icon: "fa-project-diagram")]