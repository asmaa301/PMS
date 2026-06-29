using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy_Mangement_System
{
    class Bill : Pharmacy
    {
        public int Bill_number = 0;
        public DateTime Bill_date = DateTime.Now;
        //public Pharmacy pharm;
        public Pharmacist ph;
        public Medicine med;

        // public Bill();

        public Bill(int bill_num, DateTime bill_date, string pharm_name, string pharm_add, int pharm_num) : base(pharm_name, pharm_add, pharm_num)
        {
            Bill_number = bill_num;
            Bill_date = bill_date;
        }

        public void print_bill()
        {
            Console.WriteLine("---------------------" + base.Pharmacy_name + "---------------------");
            Console.WriteLine("---------------------" + base.Pharmacy_address + "---------------------");
            Console.WriteLine("---------------------" + base.Pharmacy_number + "---------------------");
            Console.WriteLine("************************************************************************");
            //med.Medicine_type();
            med.Total();
            Console.WriteLine("************************************************************************");
            Console.WriteLine("Thankyou for choosing us ");
            Bill_number++;
        }

    }
}
