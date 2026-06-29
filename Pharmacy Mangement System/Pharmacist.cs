using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy_Mangement_System
{
    class Pharmacist : Workers
    {
        public DateTime Graduate_year;
        public int workingHours;

        //public Pharmacist(DateTime g_yaer, string w_name, int w_number, string w_email, string w_pass,int sal):base(w_name, w_number, w_email, w_pass,sal)
        //{
        //    Graduate_year = g_yaer;
        //}

        public override void readInfo()
        {
            base.readInfo();
            Console.WriteLine("Enter year of graduate:");
            Graduate_year = DateTime.Parse(Console.ReadLine());
            Console.WriteLine("Enter working hours:");
            workingHours = int.Parse(Console.ReadLine());

        }

        public override void printInfo()
        {
            base.printInfo();
            Console.WriteLine("Year of graduate: " + Graduate_year);
           
        }
        public override int Payment()
        {
            Console.Write("salary=");
            return base.Payment()*workingHours;
        }
    }
}
