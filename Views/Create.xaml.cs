namespace MobileBudgetApp.Views;

public partial class Create : ContentPage
{
	public Create()
	{
		InitializeComponent();
	}

    private async void CreateExpense_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ExpenseEntry));
    }

    private async void CreateBudget_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(BudgetEntry));
    }
}