using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semester_Project.Business_Layer
{
    class PATIENT : NON_ADMIN
    {
        public int Patient_Id { get; set; }
        public string SampleType { get; set; }
        public string RefferBy { get; set; }
        public string ArrivalDate { get; set; }
        public PATIENT(int id,string name, string address, string cellNumber, int age, string gender, string sampleType, string refferBy, string arrivalDate) :base(name,address,cellNumber,age,gender)
        {
            Patient_Id = id;
            SampleType = sampleType;
            RefferBy = refferBy;
            ArrivalDate = arrivalDate;
        }


    }
}
