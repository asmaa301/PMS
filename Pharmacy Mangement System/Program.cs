using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy_Mangement_System
{
    class Program
    {
        static void Main(string[] args)
        {
             DateTime da = DateTime.Now;
            //Pharmacist p = new Pharmacist();
            //p.readInfo();
            //p.printInfo();
            //Console.WriteLine(p.Payment());
            Admin a = new Admin();
            a.readInfo();
            a.Admin_identifiction();
            Report r = new Report(1);
            r.print_report();
            

        }
    }
}
