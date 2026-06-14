using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semester_Project.Business_Layer
{
    class LAB_TECHNICIAN : NON_ADMIN
    {
        public int Employee_Id { get; set; }
        public int Salary { get; set; }
        public string CNIC { get; set; }
        public string Degree { get; set; }
        public string University { get; set; }
        public int Experience { get; set; }

        public LAB_TECHNICIAN(int id, string name, string address, string cellNumber, int age, string gender, int salary , string cnic, string degree, string university, int experience) : base(name, address, cellNumber, age, gender)
        {
            Employee_Id = id;
            Salary = salary;
            CNIC = cnic;
            Degree = degree;
            University = university;
            Experience = experience;
        }


    }
}
