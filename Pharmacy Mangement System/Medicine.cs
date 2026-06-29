using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy_Mangement_System
{
    class Medicine
    {
        public int Medicine_id;
        public string Medicine_name;
        public decimal Medicine_price;
        public int quantity;
        public int Med_type;
        public string[,] Med_menu ={
                             //antibiotics
                             {"Augmentin","Bactrim","Zithromax","Levaquin"},
                             //painkiller
                             {"Levaquin","aspirin","Tylenol","naproxen"},
                             //hedech
                             {"Motrin","Panadoll","Advil","Nuprin"},
                             //cosmatics
                             {"shampoo","toothpaste","hand cream","face cleanser"}
                                  };
        public DateTime expire_date;
        public Admin admin;

        public Medicine(int med_id, string med_name, decimal med_price, DateTime ex_date)
        {
            Medicine_id = med_id;
            Medicine_name = med_name;
            Medicine_price = med_price;
            expire_date = ex_date;
        }

        public void Expire_date()
        {
            if (expire_date == DateTime.Now)
                Console.WriteLine("The medicine is expired");
            admin.delete_medicine();
        }

        public void Medicine_type()
        {
            Console.WriteLine("Enter the type of medicine you need (press 1-4) :");
            Console.WriteLine("1-Antibiotics          2-Painkiller \n3-Headache          4-Cosmatics");
            Med_type = int.Parse(Console.ReadLine());
            switch (Med_type)
            {
                case 1:
                    Console.WriteLine("Choose the brand of Antibiotics :");
                    Console.WriteLine("1-Augmentin          2-Bactrim\n3-Zithromax          4-Levaquin");
                    Med_type = int.Parse(Console.ReadLine());
                    switch (Med_type)
                    {
                        case 1:
                            Console.WriteLine(Med_menu[0, 0]);
                            break;
                        case 2:
                            Console.WriteLine(Med_menu[0, 1]);
                            break;
                        case 3:
                            Console.WriteLine(Med_menu[0, 2]);
                            break;
                        case 4:
                            Console.WriteLine(Med_menu[0, 3]);
                            break;
                    }
                    break;
                case 2:
                    Console.WriteLine("Choose the brand of Painkiller :");
                    Console.WriteLine("1-Levaquin          2-aspirin\n3-Tylenol          4-naproxen");
                    Med_type = int.Parse(Console.ReadLine());
                    switch (Med_type)
                    {
                        case 1:
                            Console.WriteLine(Med_menu[1, 0]);
                            break;
                        case 2:
                            Console.WriteLine(Med_menu[1, 1]);
                            break;
                        case 3:
                            Console.WriteLine(Med_menu[1, 2]);
                            break;
                        case 4:
                            Console.WriteLine(Med_menu[1, 3]);
                            break;
                    }
                    break;
                case 3:
                    Console.WriteLine("Choose the brand of Headache :");
                    Console.WriteLine("1-Motrin          2-Panadoll\n3-Advil          4-Nuprin");
                    Med_type = int.Parse(Console.ReadLine());
                    switch (Med_type)
                    {
                        case 1:
                            Console.WriteLine(Med_menu[2, 0]);
                            break;
                        case 2:
                            Console.WriteLine(Med_menu[2, 1]);
                            break;
                        case 3:
                            Console.WriteLine(Med_menu[2, 2]);
                            break;
                        case 4:
                            Console.WriteLine(Med_menu[2, 3]);
                            break;
                    }
                    break;
                case 4:
                    Console.WriteLine("Choose the brand of Headache :");
                    Console.WriteLine("1-shampoo          2-toothpaste\n3-hand cream          4-face cleanser");
                    Med_type = int.Parse(Console.ReadLine());
                    switch (Med_type)
                    {
                        case 1:
                            Console.WriteLine(Med_menu[3, 0]);
                            break;
                        case 2:
                            Console.WriteLine(Med_menu[3, 1]);
                            break;
                        case 3:
                            Console.WriteLine(Med_menu[3, 2]);
                            break;
                        case 4:
                            Console.WriteLine(Med_menu[3, 3]);
                            break;
                    }
                    break;
            }
            Console.WriteLine("enter the amount of medicine you need");
            quantity = int.Parse(Console.ReadLine());
            if (quantity >= 10)
                Console.WriteLine("sorry...! you can not buy such amount");
        }
        public decimal Total()
        {

            return Medicine_price * quantity;
        }


    }
}
