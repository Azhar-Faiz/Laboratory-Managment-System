using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semester_Project.Business_Layer
{
    class ADMIN
    {
        public string  UserName { get; set; }

        public string PassWord { get; set; }

        public ADMIN(string userName, string password)
        {
            UserName = userName;
            PassWord = password;
        }

    }
}
