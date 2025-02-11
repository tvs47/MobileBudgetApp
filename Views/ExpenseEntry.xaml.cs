using MobileBudgetApp.Models;
using System.Text.Json;

namespace MobileBudgetApp.Views;
[QueryProperty(nameof(ItemId), nameof(ItemId))]
public partial class ExpenseEntry : ContentPage
{

    public string ItemId
    {

        set
        {
            LoadExpense(value);
        }
    }

    public ExpenseEntry()
	{
		InitializeComponent();
        BindingContext = this;
    }

    
    private void LoadExpense(string fileName)
    {
        var expenseModel = new Expense
        {
            FileName = fileName,
        };

        if (File.Exists(fileName))
        {
            string content = File.ReadAllText(fileName);
            expenseModel = JsonSerializer.Deserialize<Expense>(content);
            NameEntry.Text = expenseModel.Name;
            DatePicker.Date = expenseModel.Date;
            AmountEntry.Text = expenseModel.Amount.ToString();
            CategoryPicker.SelectedItem = expenseModel.Category;
            DescriptionEntry.Text = expenseModel.Description;
        }
      
        BindingContext = expenseModel;
    }

    private async void SaveExpenseButton_Clicked(object sender, EventArgs e)
    {

      

        if (BindingContext is Models.Expense expense)
        {
            var json = JsonSerializer.Serialize(expense);
            File.WriteAllText(expense.FileName, json);
        }

        var selectedDate = DatePicker.Date;
        var expenseYear = selectedDate.Year.ToString();
        var expenseMonth = selectedDate.ToString("MMMM");

        var foldername = Path.Combine(FileSystem.AppDataDirectory, expenseYear, expenseMonth);

        if (!Directory.Exists(foldername))
        {
            Directory.CreateDirectory(foldername);
        }
        var fileName = Path.Combine(foldername, $"{Path.GetRandomFileName()}.expense.txt");

        var fileCreationTime = DateTime.Now.ToString("yyyyMMdd");

        var newExpense = new Expense
        {
            FileName = fileName,
            Name = NameEntry.Text,
            Date = selectedDate,
            Amount = Double.Parse(AmountEntry.Text),
            Category = CategoryPicker.SelectedItem.ToString(),
            Description = DescriptionEntry.Text
        };

        var content = JsonSerializer.Serialize(newExpense);
        File.WriteAllText(fileName, content);
        await Shell.Current.GoToAsync("..");
       
    }

    private async void DeleteExpenseButton_Clicked(object sender, EventArgs e)
    {
        if (BindingContext is Models.Expense expense)
        {
            File.Delete(expense.FileName);
        }
        await Shell.Current.GoToAsync("..");
    }
}