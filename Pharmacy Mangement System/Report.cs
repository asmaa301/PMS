using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy_Mangement_System
{
    class Report
    {
        public int Report_id;
        public DateTime Report_date = DateTime.Now;
        public string Report_password = "admin123";

        public Report(int r_id)
        {
            Report_id = r_id;
        }
        public void print_report()
        {
            Console.WriteLine("------------------" + Report_date + "------------------");
            Console.WriteLine("The amount of medicine still in stock :");
            Console.WriteLine("The total sold items price : ");
            Console.WriteLine("--------------------------------------------------------");

        }
    }
}
