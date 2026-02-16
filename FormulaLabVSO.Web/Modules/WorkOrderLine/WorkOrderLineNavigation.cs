using Serenity.Navigation;
using MyPages = FormulaLabVSO.WorkOrderLine.Pages;


//  WorkOrderLine Group
[assembly: NavigationMenu(int.MaxValue, "WorkOrderLine", icon: "fa-gears")]
[assembly: NavigationLink(int.MaxValue, "WorkOrderLine/Work Order Line", typeof(MyPages.WorkOrderLinePage), icon: "fa-gears")]