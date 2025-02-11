using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MobileBudgetApp.Models
{
    class MonthlyBudget
    {
        public string filename { get; set; }
        public string month { get; set; }
        public string year { get; set; }
        public double amount { get; set; }
        public DateTime creationTime { get; set; }
    }
}
