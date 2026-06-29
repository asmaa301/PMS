using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pharmacy_Mangement_System
{
    abstract class Pharmacy
    {
        public string Pharmacy_name { get; set; }
        public string Pharmacy_address { get; set; }
        public int Pharmacy_number { get; set; }

        public Pharmacy(string pharm_name, string pharm_add, int pharm_num)
        {
            Pharmacy_name = pharm_name;
            Pharmacy_address = pharm_add;
            Pharmacy_number = pharm_num;

        }
        public override string ToString() => $"{Pharmacy_name} {Pharmacy_address} {Pharmacy_number}";


    }
}
