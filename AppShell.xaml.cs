namespace MobileBudgetApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Views.BudgetEntry),
                typeof(Views.BudgetEntry));
            Routing.RegisterRoute(nameof(Views.ExpenseEntry),
                typeof(Views.ExpenseEntry));
            Routing.RegisterRoute(nameof(Views.ViewMonthlyExpenses),
               typeof(Views.ViewMonthlyExpenses));
            Routing.RegisterRoute(nameof(Views.AllBudgetsPage),
               typeof(Views.AllBudgetsPage));
        }
    }
}
