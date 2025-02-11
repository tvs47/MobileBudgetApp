using MobileBudgetApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Enumeration;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MobileBudgetApp.Controllers
{
    internal class AllBudgets
    {
        public ObservableCollection<MonthlyBudget> Budgets { get; set; }
            = new ObservableCollection<MonthlyBudget>();

        public AllBudgets() => LoadAllBudgets();

        public void LoadAllBudgets()
        {
            Budgets.Clear();

            //Get the folder where the expenses are saved
            var appDirPath = FileSystem.AppDataDirectory;

            //Read each file and deserialize it into a Expense object
            var budgets = Directory
                .EnumerateFiles(appDirPath,"*.budget.txt")
                .Select(filename =>
                {
                    return JsonSerializer.Deserialize<MonthlyBudget>(File.ReadAllText(filename));
                })
                .OrderByDescending(budget => budget.year)
                .ThenBy(budget => budget.month);

            foreach (var budget in budgets)
            {
                Budgets.Add(budget);
            }
        }
    }
}
