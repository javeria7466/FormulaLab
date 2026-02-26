using Serenity.Navigation;
using MyPages = FormulaLabVSO.Request.Pages;


//  Request Group
[assembly: NavigationMenu(int.MaxValue, "Request", icon: "fa-clipboard-list")]
[assembly: NavigationLink(int.MaxValue, "Request/Request", typeof(MyPages.RequestPage), icon: "fa-clipboard-list")]