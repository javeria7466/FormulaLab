using Serenity.Navigation;
using MyPages = FormulaLabVSO.Notification.Pages;

[assembly: NavigationMenu(int.MaxValue, "Notification", icon: "fa fa-bell")]
[assembly: NavigationLink(int.MaxValue, "Notification/Notification", typeof(MyPages.NotificationPage), icon: "fa fa-bell")]

