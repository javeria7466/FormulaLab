using Serenity.Navigation;
using MyPages = FormulaLabVSO.WorkOrder.Pages;


//  WorkOrder Group
[assembly: NavigationMenu(int.MaxValue, "WorkOrder", icon: "fa-cogs")]
[assembly: NavigationLink(int.MaxValue, "WorkOrder/Work Order", typeof(MyPages.WorkOrderPage), icon: "fa-cogs")]
[assembly: NavigationLink(int.MaxValue, "WorkOrder/Work Order Line", typeof(MyPages.WorkOrderLinePage), icon: "fa-gears")]