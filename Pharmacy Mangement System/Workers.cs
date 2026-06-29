using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy_Mangement_System
{
    class Workers
    {
        public string worker_name;
        public int worker_phone_number;
        public string worker_email;
        public string worker_password;
        public int salary=2000;

        //public Workers(//string w_name,int w_number,string w_email,string w_pass,int sal)
        //{
        //   // worker_name = w_name;
        //   // worker_phone_number = w_number;
        //    //worker_email = w_email;
        //    //worker_password = w_pass;
        //   // salary = sal;
        //}
        public virtual void readInfo()
        {
            Console.WriteLine("Enter Name:");
            worker_name = Console.ReadLine();
            Console.WriteLine("Enter Number:");
            worker_phone_number = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Email:");
            worker_email = Console.ReadLine();
            Console.WriteLine("Enter Password:");
            worker_password = Console.ReadLine();
        }
        
        public virtual void printInfo()
        {
            Console.WriteLine("Name: " + worker_name + "/" + "PhoneNumber: " + worker_phone_number + "/"+"Email: " + worker_email);
        }
        public virtual int Payment()
        {
            return salary;
        }


    }
}
