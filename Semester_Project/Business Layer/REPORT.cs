using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semester_Project.Business_Layer
{
    class REPORT
    {
        public int Patient_Id { get; set; }
        public string Test_Name { get; set; }
        public string Date { get; set; }
        public int Total { get; set; }
        public int Discount { get; set; }
        public int Amount { get; set; }

        
        public REPORT(int Patientid, string testName)
        {
            Patient_Id = Patientid;
            Test_Name = testName;

        }

        public REPORT(int total, int discount, int amount, string date)
        {
            Date = date;
            Total = total;
            Discount = discount;
            Amount = amount;
        }


    }
}
