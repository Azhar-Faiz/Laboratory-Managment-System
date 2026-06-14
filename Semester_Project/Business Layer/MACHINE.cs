using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semester_Project.Business_Layer
{
    class MACHINE
    {
        public int Machine_Id { get; set; }
        public string Name { get; set; }
        public string Company { get; set; }
        public string Model { get; set; }
        public int Price { get; set; }
        public string DateofPurchase { get; set; }
        public int Warrenty { get; set; }



        public MACHINE(int machine_Id, string name, string company, string model, int price, string dateofPurchase, int warrenty)
        {
            Machine_Id = machine_Id;
            Name = name;
            Company = company;
            Model = model;
            Price = price;
            DateofPurchase = dateofPurchase;
            Warrenty = warrenty;
        }
    }
}
