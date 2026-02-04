using Serenity.Navigation;
using MyPages = FormulaLabVSO.Request.Pages;


//  Request Group
[assembly: NavigationMenu(int.MaxValue, "Request", icon: "fas fa-paper-plane")]
[assembly: NavigationLink(int.MaxValue, "Request/Request", typeof(MyPages.RequestPage), icon: "fas fa-file-alt")]