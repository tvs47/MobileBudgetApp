using MobileBudgetApp.Controllers;

namespace MobileBudgetApp.Views;

public partial class AllBudgetsPage : ContentPage
{
	public AllBudgetsPage()
	{
		InitializeComponent();
        BindingContext = new Controllers.AllBudgets();
    }

    private void budgetCollection_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {

    }
}