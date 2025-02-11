namespace MobileBudgetApp.Views;

public partial class View : ContentPage
{
	public View()
	{
		InitializeComponent();
	}

    private async void ViewAllBudgets_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AllBudgetsPage));
    }

    private async void ViewExpenseByMonth_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ViewMonthlyExpenses));
    }
}