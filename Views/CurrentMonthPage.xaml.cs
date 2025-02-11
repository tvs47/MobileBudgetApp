using MobileBudgetApp.Controllers;
using MobileBudgetApp.Models;
using System.Collections.ObjectModel;
using System.IO.Enumeration;
using System.Text.Json;
using System.Linq;

namespace MobileBudgetApp.Views;

public partial class CurrentMonthPage : ContentPage
{

    public ObservableCollection<Expense> Expenses { get; set; }
      = new ObservableCollection<Expense>();
    private string fileName;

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

    private bool _isButtonVisible;
    public bool IsButtonVisible
    {
        get
        {
            return _isButtonVisible;
        }
        set
        {
            _isButtonVisible = value;
            OnPropertyChanged();
        }
    }

    private double _monthlyBudgetAmount;
    public double MonthlyBudgetAmount
    {
        get
        {
            return _monthlyBudgetAmount;
        }
        set
        {
            _monthlyBudgetAmount = value;
            OnPropertyChanged();
        }
    }

    // Property to calculate the total expense
    private double _totalExpense;
    public double TotalExpense
    {
        get
        {
            return _totalExpense;  
        }
        set
        {
            _totalExpense = value;
            OnPropertyChanged();
        }
    }


    public CurrentMonthPage()
    {
        InitializeComponent();
        Year = DateTime.Now.Year.ToString();
        Month = DateTime.Now.ToString("MMMM");
        _isButtonVisible = true;
        fileName = Path.Combine(FileSystem.AppDataDirectory, $"{Year}{Month}.budget.txt");

        //ExpenseController.DeleteExpensesByYearAndMonth(Year, Month);
        ExpenseController.LoadExpensesByYearAndMonth(Expenses, Year, Month);
        LoadCurrentMonthBudget();
        TotalExpense = Expenses.Sum(e => e.Amount);

        BindingContext = this;
    }

    private void LoadCurrentMonthBudget()
    {
        var budget = new MonthlyBudget
        {
            filename = fileName
        };

        if (File.Exists(budget.filename))
        {
            string content = File.ReadAllText(budget.filename);
            budget = JsonSerializer.Deserialize<MonthlyBudget>(content);
            _isButtonVisible = false;
        }
        
        MonthlyBudgetAmount = budget.amount;
    }


    protected override void OnAppearing()
    {
        LoadCurrentMonthBudget();
        ExpenseController.LoadExpensesByYearAndMonth(Expenses, Year, Month);
        TotalExpense = Expenses.Sum(e => e.Amount);
        BindingContext = this;
    }

    private async void SetBudgetButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(BudgetEntry));
    }
}