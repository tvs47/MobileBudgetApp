using MobileBudgetApp.Models;
using System;
using System.Text.Json;
namespace MobileBudgetApp.Views;

public partial class BudgetEntry : ContentPage
{
    private string month;
    private string year;
    private string fileName;

    public BudgetEntry()
	{
		InitializeComponent();
        DateTime currentDateTime = DateTime.Now;
        month = currentDateTime.ToString("MMMM");
        year = currentDateTime.Year.ToString();
        MonthPicker.SelectedItem = month;
        YearPicker.SelectedItem = currentDateTime.Year;
        LoadBudget();
    }

    protected override void OnAppearing()
    {
        LoadBudget();
    }

    private string getFileName()
    {
        fileName = Path.Combine(FileSystem.AppDataDirectory, $"{year}{month}.budget.txt");
        return fileName;
    }


    private void LoadBudget()
    {
        var budget = new MonthlyBudget
        {
            filename = getFileName(),
        };
       
        if (File.Exists(fileName))
        {
            string content = File.ReadAllText(fileName);
            budget = JsonSerializer.Deserialize<MonthlyBudget>(content);
            AmountEntry.Text = budget.amount.ToString("C");
            MonthPicker.SelectedItem = budget.month;
            YearPicker.SelectedItem = int.Parse(budget.year);

        }
        BindingContext = budget;
    }

    private void monthPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        month = MonthPicker.SelectedItem.ToString();
    }

    private void YearPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        year = YearPicker.SelectedItem.ToString();
    }



    private async void SaveBudgetButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(month) || string.IsNullOrEmpty(year))
        {
            await DisplayAlert("Error", "Please select both month and year.", "OK");
            return;
        }
        if (string.IsNullOrEmpty(AmountEntry.Text))
        {
            await DisplayAlert("Error", "Please enter an amount.", "OK");
            return;
        }

        double amount;
        if (!double.TryParse(AmountEntry.Text, out amount))
        {
            await DisplayAlert("Error", "Please enter a valid amount.", "OK");
            return;
        }

        MonthlyBudget monthlyBudget = new MonthlyBudget
        {
            filename = getFileName(),
            month = month,
            year = year,
            amount = amount,
            creationTime = DateTime.Now
        };

        string jsonBudgetString = JsonSerializer.Serialize(monthlyBudget);

        // Save the JSON string to a file   

        File.WriteAllText(fileName, jsonBudgetString);
        await Shell.Current.GoToAsync("..");

    }
}