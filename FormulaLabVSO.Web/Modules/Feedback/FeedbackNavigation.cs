using Serenity.Navigation;
using MyPages = FormulaLabVSO.Feedback.Pages;


// Feedback Management Group
[assembly: NavigationMenu(int.MaxValue, "Feedback", icon: "fa fa-star")]
[assembly: NavigationLink(int.MaxValue, "Feedback/Feedback", typeof(MyPages.FeedbackPage), icon: "fa fa-star")]