using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semester_Project.Business_Layer
{
    class EXPENDITURE
    {

        public string Date { get; set; }
        public int ElectricityBill { get; set; }
        public int GasBill { get; set; }
        public int WaterBill { get; set; }
        public int MachineExp { get; set; }
        public int Total { get; set; }
        public int ans;

        public EXPENDITURE(string date, int electricityBill, int gasBill, int waterBill, int machineExp)
        {
            ans = electricityBill + gasBill + waterBill + machineExp;
            Date = date;
            ElectricityBill = electricityBill;
            GasBill = gasBill;
            WaterBill = waterBill;
            MachineExp = machineExp;
            Total = ans;
        }

        public EXPENDITURE(string date, int electricityBill, int gasBill, int waterBill, int machineExp,int total)
        {
            Date = date;
            ElectricityBill = electricityBill;
            GasBill = gasBill;
            WaterBill = waterBill;
            MachineExp = machineExp;
            Total = total;
        }

        public override string ToString()
        {
            return string.Format("Date: \t{0}\nElectricity Bill: {1}\nGas Bill: \t{2}\nWater Bill: \t{3}\nMachinary Bill: {4}",Date,ElectricityBill,GasBill,WaterBill,MachineExp);
        }

    }
}
