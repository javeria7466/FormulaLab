using Serenity.Navigation;
using MyPages = FormulaLabVSO.FormulaLine.Pages;

//  FormulaLine Group
[assembly: NavigationMenu(int.MaxValue, "FormulaLine", icon: "fa-leaf")]
[assembly: NavigationLink(int.MaxValue, "FormulaLine/Formula Line", typeof(MyPages.FormulaLinePage), icon: "fa-leaf")]