using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy_Mangement_System
{
    class Admin : Workers
    {
        public int workingDays;
        public Report r;
        public Medicine med;
        public void Admin_identifiction()
        {
            if (base.worker_password=="admin123")
            {
                r.print_report();//containes all the functions 
            }
            else
            {
                Console.WriteLine("Sorry..! invalied password....");
                System.Environment.Exit(0);
            }
        }
        public override void readInfo()
        {
            base.readInfo();
            Console.WriteLine("Enter the days you'v worked:");
            workingDays = int.Parse(Console.ReadLine());
        }
        public override void printInfo()
        {
            base.printInfo();
            Console.WriteLine("working days: " + workingDays);
        }
        public override int Payment()
        {
            return (base.Payment()*workingDays*6)+3000;
            //2000 bouns for admin and full time workers
            //6 is the working hours per day
        }

        public void add_medicine()
        {
            Console.WriteLine("Enter the name of medicine you want to add : ");
            med.Medicine_name = Console.ReadLine();
            Console.WriteLine("Enter which catigory to add in :");
            Console.WriteLine("1-Antibiotics          2-Painkiller \n3-Headache          4-Cosmatics");
            med.Med_type = int.Parse(Console.ReadLine());
            switch (med.Med_type)
            {
                case 1:
                    med.Med_menu[0, 4] = med.Medicine_name;
                    break;
                case 2:
                    med.Med_menu[1, 4] = med.Medicine_name;
                    break;
                case 3:
                    med.Med_menu[2, 4] = med.Medicine_name;
                    break;
                case 4:
                    med.Med_menu[3, 4] = med.Medicine_name;
                    break;
            }
        }
        public void delete_medicine()
        {
            while (med.expire_date == DateTime.Now)
            {
                Console.WriteLine("warnning expired medicine");
                Array.Clear(med.Med_menu, 0, med.Med_menu.Length);
            }

        }
    }
}
