using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Act1Finals
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class Vehicle 
        {
            public string PlateNum { get; set; }
            public string VehicType { get; set; }   
            public int HoursPark { get; set; }
            public string AssignedSlot { get; set; }
            public string Discount { get; set; }

            public Vehicle(string plateNum, string vehicType, int hoursPark, string assignedSlot, string discount)
            {
                PlateNum = plateNum;
                VehicType = vehicType;
                HoursPark = hoursPark;
                AssignedSlot = assignedSlot;
                Discount = discount;
            }
        }
            public double CalculateStandardFee(string VehicType, int hoursPark)
            {
                double rate = 0;
                switch (VehicType)
                {
                    case "Car": rate = 50; break;
                    case "Motorcycle": rate = 30; break;
                    case "Truck": rate = 70; break;
                }
                return rate * hoursPark;
        }
            public double CalculateTotal(int HoursPark, string VehicType, string Discount)
            {
                double standardFee = CalculateStandardFee(VehicType, HoursPark);
                double overtimeFee = 0;
                if (HoursPark > 2)
                {
                    overtimeFee = (HoursPark - 2) * 20;
                }
                double serviceCharge = standardFee * 0.1;
                double total = standardFee + overtimeFee + serviceCharge;
            if (Discount == "Senior Citizen" || Discount == "Employee") 
                {
                    total *= 0.8;
                }
                return total;
        }

        private void PlateNum_TextChanged(object sender, EventArgs e)
        {

        }

        private void VehicType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void HoursPark_TextChanged(object sender, EventArgs e)
        {

        }

        private void AssignedSlot_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string plate = PlateNum.Text;
            string vehicle = VehicType.Text;
            int hours = int.Parse(HoursPark.Text);
            string slot = AssignedSlot.Text;

            int OTFee = hours - 8;
            if (OTFee < 0)
            {
                OTFee = 0;
            } else
            {
                OTFee = OTFee * 20;

            }
            OvertimeFee.Text = OTFee.ToString();
            FPlateNum.Text = plate;
            VehicleInfo.Text = vehicle;
            Slot.Text = slot;

            double standard = CalculateStandardFee(vehicle, hours);
            double service = standard * 0.10;

            double overtime = 0;
            if (hours > 2)
            {
                overtime = (hours - 2) * 20;
            }

            double total = CalculateTotal(hours, vehicle, Discount);

            FPlateNum.Text = plate;
            VehicleInfo.Text = vehicle;
            Slot.Text = slot;
            StandardFee.Text = standard.ToString("N2");
            OvertimeFee.Text = overtime.ToString("N2");
            ServiceCharge.Text = service.ToString("N2");
            Total.Text = total.ToString("N2");
        }


        }   

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        private void FPlateNum_TextChanged(object sender, EventArgs e)
        {

        }

        private void VehicleInfo_TextChanged(object sender, EventArgs e)
        {

        }

        private void Slot_TextChanged(object sender, EventArgs e)
        {

        }

        private void OvertimeFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void StandardFee_TextChanged(object sender, EventArgs e)
        {

        }

        private void ServiceCharge_TextChanged(object sender, EventArgs e)
        {

        }

        private void Total_TextChanged(object sender, EventArgs e)
        {

        }

        private void Discount_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void PayAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void Change_TextChanged(object sender, EventArgs e)
        {

        }

        private void Receipt_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ProcessPayment_Click(object sender, EventArgs e)
        {

        }

        private void GenerateReceipt_Click(object sender, EventArgs e)
        {

        }

        private void ClearForm_Click(object sender, EventArgs e)
        {

        }
    }
}
