using Microsoft.Maui.Storage;
using MobileBudgetApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MobileBudgetApp.Controllers
{
    public static class ExpenseController
    {
        public static void LoadExpensesByYearAndMonth(ObservableCollection<Expense> expenses,string year, string month)
        {
            expenses.Clear();

            // filename with the subfolders
            var folderName = Path.Combine(FileSystem.AppDataDirectory, year, month);

            //Read each file and deserialize it into a Note object
            var monthlyexpenses = Directory
                          .EnumerateFiles(folderName, "*.expense.txt")
                          .Select(filename =>
                           {
                                return JsonSerializer.Deserialize<Expense>(File.ReadAllText(filename));
                           });

            foreach (var expense in monthlyexpenses)
            {
                expenses.Add(expense);
            }
        }

        //cleanup
        public static void DeleteExpensesByYearAndMonth( string year, string month)
        {

            // filename with the subfolders
            var folderName = Path.Combine(FileSystem.AppDataDirectory, year, month);

            //Read each file and deserialize it into a Note object
            var monthlyexpenses = Directory
                          .EnumerateFiles(folderName, "*.expense.txt", SearchOption.AllDirectories)
                          .ToList();
                          
            foreach (var filename in monthlyexpenses)
            {
                File.Delete(filename);
            }

            //Read each file and deserialize it into a Note object
            var monthlybudgets = Directory
                          .EnumerateFiles(FileSystem.AppDataDirectory, "*.budget.txt", SearchOption.AllDirectories)
                          .ToList();

            foreach (var filename in monthlybudgets)
            {
                File.Delete(filename);
            }
        }

    }
}
