using Serenity.Navigation;
using MyPages = FormulaLabVSO.Survey.Pages;

//  Survey Group
[assembly: NavigationMenu(int.MaxValue, "Survey", icon: "fa fa-poll")]
[assembly: NavigationLink(int.MaxValue, "Survey/Survey", typeof(MyPages.SurveyPage), icon: "fa fa-poll")]