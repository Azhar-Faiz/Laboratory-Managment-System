using System;
using System.Collections.Generic;
using System.Data.Sql;
using System.Data.SqlClient;
//Connection Class
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Semester_Project.Business_Layer;
using Semester_Project.Presentation_Layer;

namespace Semester_Project.Data_Layer
{
    static class Connection
    {
        public static SqlConnection GetConnection()
        {
            SqlConnection MyConnect = new SqlConnection("Data Source=DESKTOP-1U9KS9D\\POPOYE;Initial Catalog=Proj1;Integrated Security=True");
            MyConnect.Open();
            return MyConnect;
        }

        public static DataTable GetWholeTableData(string tbname)
        {
            SqlConnection myConnect = GetConnection();
            string Query = "Select * From " + tbname + ";";

            SqlCommand myCmd = new SqlCommand(Query, myConnect);

            SqlDataAdapter myAdapter = new SqlDataAdapter();
            myAdapter.SelectCommand = myCmd;

            DataTable myTable = new DataTable();
            myAdapter.Fill(myTable);

            return myTable;
        }

        public static void AddNewTest(TEST t)
        {
            try
            {
                SqlConnection myConnect = GetConnection();

                string Query = "INSERT INTO TEST VALUES('" + t.Name + "','" + t.Price + "');";
                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();

                MessageBox.Show("Data Enter Successfully", "ADD", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                MessageBox.Show("Name Repeition", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void AddMachineData(MACHINE m)
        {
            try
            {
                SqlConnection myConnect = GetConnection();

                string Query = "INSERT INTO MACHINE VALUES('" + m.Machine_Id + "','" + m.Company + "', '" + m.Name + "','" + m.Warrenty + "','" + m.Model + "', '" + m.Price + "', '" + m.DateofPurchase + "');";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();

                MessageBox.Show("Data Enter Successfully", "New Machine Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                MessageBox.Show("ID Repetition", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static bool AddNewPatient(PATIENT p)
        {
            try
            {
                SqlConnection myConnect = GetConnection();

                string Query = "INSERT INTO PATIENT VALUES('" + p.Patient_Id + "','" + p.Name + "', '" + p.Age + "', '" + p.Gender + "', '" + p.ArrivalDate + "', '" + p.Address + "', '" + p.CellNumber + "', '" + p.RefferBy + "', '" + p.SampleType + "');";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();

                MessageBox.Show("Data Enter Successfully", "ADD", MessageBoxButtons.OK, MessageBoxIcon.Information);


                return true;
            }
            catch (SqlException)
            {
                MessageBox.Show("ID Repetition", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

        }

        public static SqlDataReader GetTestNames()
        {
            SqlConnection myConnect = GetConnection();
            string query = "Select Test_Name FROM TEST;";

            SqlCommand cmd = new SqlCommand(query, myConnect);

            SqlDataReader myReader = cmd.ExecuteReader();

            return myReader;
        }

        public static SqlDataReader GetPateintIDs()
        {
            SqlConnection myConnect = GetConnection();
            string query = "Select Patient_Id FROM PATIENT;";

            SqlCommand cmd = new SqlCommand(query, myConnect);

            SqlDataReader myReader = cmd.ExecuteReader();

            return myReader;
        }

        public static void UpdateTestRecord(TEST t)
        {
            try
            {
                SqlConnection myConnection = GetConnection();
                string Query = "UPDATE TEST SET Test_Name = '" + t.Name + "', Test_Price = '" + t.Price + "' WHERE Test_Name = '" + t.Name + "'";

                SqlCommand myCmd = new SqlCommand(Query, myConnection);
                myCmd.ExecuteNonQuery();
                MessageBox.Show("Successfully Updated!", "Test Record Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                MessageBox.Show("Error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static TEST GiveTestDetails(string name)
        {
            SqlConnection myConnect = GetConnection();
            string Query = "SELECT Test_Name, Test_Price FROM TEST WHERE Test_Name ='" + name + "';";
            SqlCommand myCommand = new SqlCommand(Query, myConnect);

            SqlDataReader myReader = myCommand.ExecuteReader();
            string nname = "";
            int price = 0;
            while (myReader.Read())
            {

                nname = myReader[0].ToString();
                price = int.Parse(myReader[1].ToString());
                break;
            }
            TEST t1 = new TEST(nname, price);
            return t1;
        }

        public static void DeleteTest(TEST t)
        {
            try
            {
                SqlConnection myConnect = GetConnection();
                string Query = "DELETE FROM TEST where Test_Name = '" + t.Name + "';";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();
            }
            catch (SqlException)
            {
                MessageBox.Show("This Test in not Present", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public static PATIENT GetPatientDetails(int id)
        {
            SqlConnection myConnect = GetConnection();
            string Query = "SELECT Patient_Name,Age,Gender,Arrival_Date,Patient_Address,Cell_Number,Referred_By,Sample_Type,Patient_Id FROM PATIENT where Patient_Id = '" + id + "';";

            SqlCommand myCmd = new SqlCommand(Query, myConnect);

            SqlDataReader myReader = myCmd.ExecuteReader();

            int newid = 0;
            string name = "";
            int age = 0;
            string gender = "";
            string date = "";
            string address = "";
            string cellNumber = "";
            string reffer = "";
            string sampletype = "";

            while (myReader.Read())
            {
                name = myReader[0].ToString();
                age = int.Parse(myReader[1].ToString());
                gender = myReader[2].ToString();
                date = myReader[3].ToString();
                address = myReader[4].ToString();
                cellNumber = myReader[5].ToString();
                reffer = myReader[6].ToString();
                sampletype = myReader[7].ToString();
                newid = int.Parse(myReader[8].ToString());
                break;
            }

            PATIENT p1 = new PATIENT(newid, name, address, cellNumber, age, gender, sampletype, reffer, date);
            p1.Name = name;
            return p1;
        }

        public static void UpdatePatientData(PATIENT p, int id)
        {
            try
            {
                SqlConnection myConnect = GetConnection();
                string Query = "UPDATE PATIENT SET Patient_Id = '" + p.Patient_Id + "', Patient_Name = '" + p.Name + "', Age = '" + p.Age + "', Gender = '" + p.Gender + "', Arrival_Date = '" + p.ArrivalDate + "', Patient_Address = '" + p.Address + "', Cell_Number = '" + p.CellNumber + "', Referred_By = '" + p.RefferBy + "', Sample_Type = '" + p.SampleType + "'  WHERE Patient_Id = " + id + "";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();
                MessageBox.Show("Record Updated Successfully!", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (SqlException)
            {
                MessageBox.Show("ID does not Exist!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public static void DeletePatient(int id)
        {
            SqlConnection sqlConnection = GetConnection();
            string Query = "DELETE FROM PATIENT WHERE Patient_Id =  '" + id + "';";
            SqlCommand sqlCommand = new SqlCommand(Query, sqlConnection);

            sqlCommand.ExecuteNonQuery();
        }

        public static void AddExpRecord(EXPENDITURE e1)

        {
            try
            {
                SqlConnection myConnect = GetConnection();
                string Query = "INSERT INTO EXPENDITURE VALUES ('" + e1.Date + "','" + e1.ElectricityBill + "','" + e1.GasBill + "','" + e1.WaterBill + "','" + e1.MachineExp + "','" + e1.Total + "');";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();
                MessageBox.Show("New Record Added!", "ADD", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                MessageBox.Show("ID Repetition", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public static SqlDataReader GetExpDate()
        {
            SqlConnection myConnect = GetConnection();
            string Query = "Select Exp_Date FROM EXPENDITURE";

            SqlCommand myCmd = new SqlCommand(Query, myConnect);

            SqlDataReader myReader = myCmd.ExecuteReader();
            return myReader;
        }

        public static EXPENDITURE GetExpDetails(string date)
        {
            SqlConnection myConnect = GetConnection();
            string Query = "Select * FROM EXPENDITURE WHERE Exp_Date = '" + date + "'";

            SqlCommand myCmd = new SqlCommand(Query, myConnect);

            SqlDataReader MyReader = myCmd.ExecuteReader();

            string date1 = "";
            int elecbill = 0;
            int gasbill = 0;
            int waterbill = 0;
            int machinebill = 0;

            while (MyReader.Read())
            {
                date1 = MyReader[0].ToString();
                elecbill = int.Parse(MyReader[1].ToString());
                gasbill = int.Parse(MyReader[2].ToString());
                waterbill = int.Parse(MyReader[3].ToString());
                machinebill = int.Parse(MyReader[4].ToString());
                break;
            }

            EXPENDITURE e1 = new EXPENDITURE(date1, elecbill, gasbill, waterbill, machinebill);
            return e1;

        }

        public static void UpdateExp(EXPENDITURE e1)
        {
            SqlConnection myConnect = GetConnection();
            string query = "UPDATE EXPENDITURE SET  Electricity_Bill = '" + e1.ElectricityBill + "', Gas_Bill = '" + e1.GasBill + "', Water_Bill = '" + e1.WaterBill + "',  Machine_Exp= '" + e1.MachineExp + "', Total = '" + e1.Total + "' WHERE Exp_Date = '" + e1.Date + "'";

            SqlCommand myCmd = new SqlCommand(query, myConnect);
            myCmd.ExecuteNonQuery();
        }

        public static void DeleteExpRecord(string date)
        {
            SqlConnection myConnect = GetConnection();
            string Query = "DELETE FROM EXPENDITURE WHERE Exp_Date = '" + date + "'";

            SqlCommand myCmd = new SqlCommand(Query, myConnect);
            myCmd.ExecuteNonQuery();
        }

        public static SqlDataReader GetMachineIds()
        {
            SqlConnection myConnect = GetConnection();
            string Query = "SELECT Machine_Id FROM MACHINE";

            SqlCommand myCmd = new SqlCommand(Query, myConnect);

            SqlDataReader myReader = myCmd.ExecuteReader();
            return myReader;
        }

        public static MACHINE GetMachineDetaile(int id)
        {
            SqlConnection myConnect = GetConnection();
            string Query = "Select Company_Name,Machine_Name,Warrenty,Price,Purchasing_Date,Model FROM MACHINE WHERE Machine_Id = '" + id + "'";

            SqlCommand myCmd = new SqlCommand(Query, myConnect);

            SqlDataReader myReader = myCmd.ExecuteReader();
            string cname = "";
            string mname = "";
            string model = "";
            string pdate = "";
            int price = 0;
            int warrenty = 0;

            while (myReader.Read())
            {
                cname = myReader[0].ToString();
                mname = myReader[1].ToString();
                warrenty = int.Parse(myReader[2].ToString());
                price = int.Parse(myReader[3].ToString());
                pdate = myReader[4].ToString();
                model = myReader[5].ToString();
                break;
            }

            MACHINE m1 = new MACHINE(id, mname, cname, model, price, pdate, warrenty);
            return m1;
        }

        public static void UpdateMachineRecord(MACHINE m)
        {
            try
            {
                SqlConnection myConnect = GetConnection();
                string Query = "UPDATE MACHINE SET Machine_Id = '" + m.Machine_Id + "',Machine_Name = '" + m.Name + "',Company_Name = '" + m.Company + "',Warrenty = '" + m.Warrenty + "',Model = '" + m.Model + "',Price = '" + m.Price + "',Purchasing_Date = '" + m.DateofPurchase + "' WHERE Machine_Id = '" + m.Machine_Id + "';";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();
            }
            catch (SqlException)
            {
                MessageBox.Show("Invalid ID", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public static void DeleteMachineRecord(int id)
        {
            try
            {
                SqlConnection myConnect = GetConnection();
                string Query = "DELETE FROM MACHINE WHERE Machine_Id = '" + id + "'";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();
            }
            catch (SqlException)
            {
                MessageBox.Show("Invalid ID", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public static SqlDataReader GetPatientIDs()
        {
            SqlConnection myConnect = GetConnection();
            string Query = "SELECT Patient_Id FROM PATIENT;";

            SqlCommand myCmd = new SqlCommand(Query, myConnect);

            SqlDataReader myReader = myCmd.ExecuteReader();

            return myReader;
        }

        public static void NewAdmin(string userName, string password)
        {
            try
            {
                SqlConnection myConnect = GetConnection();

                string Query = "insert into ADMIN_T Values('" + userName + "', '" + password + "'); ";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();

                MessageBox.Show("New Admin Added", "ADD", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (SqlException)
            {
                MessageBox.Show("This User is Already Present", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public static bool GetCredentials(string inname, string inpassword)
        {
            SqlConnection myConnect = GetConnection();
            string Query = "SELECT * FROM ADMIN_T";

            SqlCommand myCmd = new SqlCommand(Query, myConnect);

            SqlDataReader myReader = myCmd.ExecuteReader();

            string name = "";
            string password = "";

            while (myReader.Read())
            {
                name = myReader[0].ToString();
                password = myReader[1].ToString();
                if (name == inname && password == inpassword)
                {
                    return true;
                }
            }
            return false;
        }

        public static int GetTestPrice(string name)
        {
            using (SqlConnection myConnect = GetConnection())
            {
                int price = 0;
                string Query = "Select Test_Price FROM TEST WHERE Test_Name = '" + name + "'";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);

                SqlDataReader myReader = myCmd.ExecuteReader();

                while (myReader.Read())
                {
                    price = int.Parse(myReader[0].ToString());
                    break;
                }
                return price;
            }
        }

        public static SqlDataReader GetEmployeeIDs()
        {
            SqlConnection myConnect = GetConnection();
            string Query = "SELECT LT_Id FROM LAB_TECHNICIAN;";

            SqlCommand myCmd = new SqlCommand(Query, myConnect);

            SqlDataReader myReader = myCmd.ExecuteReader();
            return myReader;
        }

        public static void AddEmployee(LAB_TECHNICIAN l)
        {
            try
            {
                SqlConnection myConnect = GetConnection();
                string Query = "INSERT INTO LAB_TECHNICIAN VALUES('" + l.Employee_Id + "', '" + l.Name + "', " + l.Age + ", '" + l.Gender + "', '" + l.Degree + "', '" + l.University + "', " + l.Experience + ", '" + l.Address + "', '" + l.CellNumber + "', '" + l.CNIC + "', " + l.Salary + "); ";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();
                MessageBox.Show("New Employee Record Added", "ADD", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                MessageBox.Show("ID Repetition", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void DeleteEmployeeRecord(int id)
        {
            try
            {
                SqlConnection myConnect = GetConnection();
                string Query = "DELETE FROM LAB_TECHNICIAN WHERE LT_Id = '" + id + "'";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();
            }
            catch (SqlException)
            {
                MessageBox.Show("Invalid ID", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public static void UpdateEmpRecord(LAB_TECHNICIAN l)
        {
            try
            {
                SqlConnection myConnect = GetConnection();
                string Query = "UPDATE  LAB_TECHNICIAN SET LT_Id = '" + l.Employee_Id + "', LT_Name =  '" + l.Name + "', Age =  " + l.Age + ", Gender =  '" + l.Gender + "', Degree_Diplome = '" + l.Degree + "', University = '" + l.University + "', Experience = " + l.Experience + ", Doctor_Address = '" + l.Address + "', Cell_Number = '" + l.CellNumber + "', CNIC = '" + l.CNIC + "', Salary = " + l.Salary + "; ";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();
                MessageBox.Show("Employee Record Updated!", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException)
            {
                MessageBox.Show("Error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static LAB_TECHNICIAN GetEmployeeDetails(int id)
        {
            SqlConnection myConnect = GetConnection();
            string Query = "SELECT * FROM LAB_TECHNICIAN WHERE LT_Id = '" + id + "'";
            SqlCommand myCmd = new SqlCommand(Query, myConnect);

            SqlDataReader myReader = myCmd.ExecuteReader();
            int Emp_id = 0;
            string name = "";
            int age = 0;
            string Gender = "";
            string Degree = "";
            string Universty = "";
            int Experience = 0;
            string Address = "";
            string Number = "";
            string CNIC = "";
            int salary = 0;
            while (myReader.Read())
            {
                Emp_id = int.Parse(myReader[0].ToString());
                name = myReader[1].ToString();
                age = int.Parse(myReader[2].ToString());
                Gender = myReader[3].ToString();
                Degree = myReader[4].ToString();
                Universty = myReader[5].ToString();
                Experience = int.Parse(myReader[6].ToString());
                Address = myReader[7].ToString();
                Number = myReader[8].ToString();
                CNIC = myReader[9].ToString();
                salary = int.Parse(myReader[10].ToString());
                break;
            }

            LAB_TECHNICIAN l = new LAB_TECHNICIAN(Emp_id, name, Address, Number, age, Gender, salary, CNIC, Degree, Universty, Experience);

            return l;
        }

        public static void PatientTest(REPORT pt)
        {
            SqlConnection myConnect = GetConnection();
            string Query = "INSERT INTO REPORT(Patient_Id,Test_Name) VALUES('" + pt.Patient_Id + "','" + pt.Test_Name + "')";

            SqlCommand myCmd = new SqlCommand(Query, myConnect);
            myCmd.ExecuteNonQuery();
        }

        public static SqlDataReader GetPatientTestName(int id)
        {
            SqlConnection myConnect = GetConnection();
            string Query = "SELECT Test_Name FROM REPORT WHERE Patient_Id = '" + id + "'";

            SqlCommand myCmd = new SqlCommand(Query, myConnect);

            SqlDataReader myReader = myCmd.ExecuteReader();
            return myReader;
        }

        public static void EnterAmount(REPORT r, int id)
        {
            try
            {
                SqlConnection myConnect = GetConnection();
                string Query = "UPDATE REPORT SET Entry_Date = '" + r.Date + "', total = '" + r.Total + "', discount = '" + r.Discount + "', amount = '" + r.Amount + "' WHERE Patient_Id = '" + id + "'";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();
            }
            catch (SqlException)
            {
                MessageBox.Show("ID not Found!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static int GetTestQuantity(int id)
        {
            SqlConnection myConnect = GetConnection();
            string Query = "select count(Test_Name) from REPORT where Patient_Id = " + id + "";

            SqlCommand myCmd = new SqlCommand(Query, myConnect);
            SqlDataReader myReader = myCmd.ExecuteReader();

            int number = 0;

            while (myReader.Read())
            {
                number = int.Parse(myReader[0].ToString());
                break;
            }
            return number;
        }

        public static REPORT GetPriceInfo(int id)
        {
            SqlConnection myConnect = GetConnection();
            string Query = "select total,discount,amount,Entry_Date from REPORT where Patient_Id = " + id + "";

            SqlCommand myCmd = new SqlCommand(Query, myConnect);

            SqlDataReader myReader = myCmd.ExecuteReader();
            int total = 0;
            int discount = 0;
            int price = 0;
            string date = "";

            while (myReader.Read())
            {
                if (myReader[0].ToString() != string.Empty)
                {
                    total = int.Parse(myReader[0].ToString());
                }
                else
                {
                    total = 0;
                }
                if (myReader[1].ToString() != string.Empty)
                {
                    discount = int.Parse(myReader[1].ToString());
                }
                else
                {
                    discount = 0;
                }
                if (myReader[2].ToString() != string.Empty)
                {
                    price = int.Parse(myReader[2].ToString());
                }
                else
                {
                    price = 0;
                }
                if (myReader[3].ToString() != string.Empty)
                {
                    date = myReader[3].ToString();
                }
                else
                {
                    date = "";
                }
                break;
            }

            REPORT r = new REPORT(total, discount, price, date);
            return r;
        }

        public static int GetExpenses(string num)
        {
            SqlConnection myConnect = GetConnection();
            string query1 = "Select SUM(Total) FROM EXPENDITURE WHERE Exp_Date LIKE '%-" + num + "-%'";

            SqlCommand myCmd = new SqlCommand(query1, myConnect);
            SqlDataReader myReader = myCmd.ExecuteReader();

            int total = 0;

            while (myReader.Read())
            {
                if (myReader[0].ToString() != string.Empty)
                {
                    total = Convert.ToInt32(myReader[0].ToString());
                }
                else
                {
                    total = 0;
                }
                break;
            }
            return total;
        }

        public static int GetPrice(int num)
        {
            SqlConnection myConnect = GetConnection();
            string query1 = "create view Income as select Patient_Id, MIN(amount) as Total FROM REPORT WHERE Entry_Date LIKE '" + num + "%' Group by Patient_Id;";
            SqlCommand Cmd1 = new SqlCommand(query1, myConnect);
            Cmd1.ExecuteNonQuery();

            string query2 = " select Sum(Total) from Income";
            SqlCommand Cmd2 = new SqlCommand(query2, myConnect);

            SqlDataReader myReader = Cmd2.ExecuteReader();

            int income = 0;
            while (myReader.Read())
            {
                if (myReader[0].ToString() != string.Empty)
                {
                    income = Convert.ToInt32(myReader[0].ToString());
                }
                else
                {
                    income = 0;
                }
            }
            myReader.Close();

            string query3 = "drop view Income";
            SqlCommand Cmd3 = new SqlCommand(query3, myConnect);
            Cmd3.ExecuteNonQuery();

            return income;
        }

        public static DataTable GetMonthltPatient(int num)
        {
            SqlConnection myConnect = GetConnection();
            string Query = "SELECT * FROM PATIENT WHERE Arrival_Date LIKE '%0" + num + "%';";

            SqlCommand myCmd = new SqlCommand(Query, myConnect);

            SqlDataAdapter myAdapter = new SqlDataAdapter();
            myAdapter.SelectCommand = myCmd;

            DataTable myTable = new DataTable();
            myAdapter.Fill(myTable);

            return myTable;
        }

        public static void DelMonthlyPatient(int num)
        {
            try
            {
                SqlConnection myConnect = GetConnection();
                string Query = "DELETE FROM PATIENT WHERE Arrival_Date LIKE '%0" + num + "%'";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();
            }
            catch (SqlException)
            {
                MessageBox.Show("Error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void TruncatePatient()
        {
            try
            {
                SqlConnection myConnect = GetConnection();
                string Query = "DELETE FROM PATIENT";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();
            }
            catch (SqlException)
            {
                MessageBox.Show("Error", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void TruncateExp()
        {
            try
            {
                SqlConnection myConnect = GetConnection();
                string Query = "DELETE FROM EXPENDITURE";

                SqlCommand myCmd = new SqlCommand(Query, myConnect);
                myCmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                MessageBox.Show("Error!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static int GetNumber(string name)
        {
            SqlConnection myConnect = GetConnection();
            string Query = "SELECT COUNT(*) FROM " + name;

            SqlCommand myCmd = new SqlCommand(Query, myConnect);

            SqlDataReader myReader = myCmd.ExecuteReader();
            int number = 0;
            while (myReader.Read())
            {
                if (myReader[0].ToString() != string.Empty)
                {
                    number = int.Parse(myReader[0].ToString());
                    break;
                }
                else
                {
                    number = 0;
                }

            }

            return number;
        }

    }
}
