using MobileBudgetApp.Controllers;
using MobileBudgetApp.Models;
using System.Collections.ObjectModel;

namespace MobileBudgetApp.Views;

public partial class ViewMonthlyExpenses : ContentPage
{
    public ObservableCollection<Expense> Expenses { get; set; }
      = new ObservableCollection<Expense>();

    private string _year;
    public string Year
    {
        get
        {
            return _year;
        }
        set
        {
            _year = value;
            OnPropertyChanged();
        }
    }

    private string _month;
    public string Month
    {
        get
        {
            return _month;
        }
        set
        {
            _month = value;
            OnPropertyChanged();
        }
    }

    public ViewMonthlyExpenses()  
	{
		InitializeComponent();
        Year = DateTime.Now.Year.ToString();
        Month = DateTime.Now.ToString("MMMM");
        ExpenseController.LoadExpensesByYearAndMonth(Expenses, Year , Month);
    }

    private void monthPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (MonthPicker.SelectedItem != null)
        {
            Month = MonthPicker.SelectedItem.ToString();
        }
    }

    private void YearPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (YearPicker.SelectedItem != null)
        {
            Year = YearPicker.SelectedItem.ToString();
        }
    }

    private void OnViewExpensesClicked(object sender, EventArgs e)
    {
        ExpenseController.LoadExpensesByYearAndMonth(Expenses, Year, Month);
        BindingContext = this;
    }

    protected override void OnAppearing()
    {
        ExpenseController.LoadExpensesByYearAndMonth(Expenses, Year, Month);
        BindingContext = this;
    }

    private async void ExpensesByMonthCollection_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count != 0)
        {
            var expense = (Models.Expense)e.CurrentSelection[0];

                await Shell.Current.GoToAsync(
                    $"{nameof(ExpenseEntry)}?{nameof(ExpenseEntry.ItemId)}={expense.FileName}");

        }
    }
}