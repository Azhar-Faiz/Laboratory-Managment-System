using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semester_Project.Business_Layer
{
    class NON_ADMIN
    {

        public string Name { get; set; }
        public string Address { get; set; }
        public string CellNumber { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }

        public NON_ADMIN(string name, string address,string cellNumber, int age, string gender)
        {
            Name = name;
            Address = address;
            CellNumber = cellNumber;
            Age = age;
            Gender = gender;
        }

    }
}
