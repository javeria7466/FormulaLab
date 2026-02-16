using Serenity.Navigation;
using MyPages = FormulaLabVSO.Formula.Pages;

//  Formula Group
[assembly: NavigationMenu(int.MaxValue, "Formula", icon: "fa fa-flask")]
[assembly: NavigationLink(int.MaxValue, "Formula/Formula", typeof(MyPages.FormulaPage), icon: "fa fa-flask")]