using Serenity.Navigation;
using MyPages = FormulaLabVSO.Notification.Pages;

//  Notification Group
[assembly: NavigationMenu(int.MaxValue, "Notification", icon: "fa-bell")]
[assembly: NavigationLink(int.MaxValue, "Notification/Notification", typeof(MyPages.NotificationPage), icon: "fa-bell")]