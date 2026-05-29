using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PayrolllApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculateNetPay_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtContractorName.Text))
            {
                MessageBox.Show("Please enter the contractor's name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtHoursWorked.Text, out double hoursWorked) || hoursWorked < 0)
            {
                MessageBox.Show("Please enter a valid, positive number for hours worked.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtDependents.Text, out int dependents) || dependents < 0)
            {
                MessageBox.Show("Please enter a valid, positive number for dependents.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dependents > 10)
            {
                MessageBox.Show("The number of dependents cannot exceed 10.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double grossPay = PayrollCalculator.CalculateGrossPay(hoursWorked);

            double payeDeduction = PayrollCalculator.CalculatePAYE(grossPay, dependents);

            double uifDeduction = PayrollCalculator.CalculateUIF(grossPay);

            double membershipFee = PayrollCalculator.CalculateMembershipFee(grossPay);

            double totalDeductions = payeDeduction + uifDeduction + membershipFee;

            double netPay = PayrollCalculator.CalculateNetPay(
                                grossPay,
                                uifDeduction,
                                payeDeduction,
                                membershipFee);

            lblGross.Text = grossPay.ToString("C");
            lblPAYEDeduction.Text = payeDeduction.ToString("C");
            lblUIFDeduction.Text = uifDeduction.ToString("C");
            lblMembershipFee.Text = membershipFee.ToString("C");
            lblTotalDeduction.Text = totalDeductions.ToString("C");
            lblNetPay.Text = netPay.ToString("C");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtContractorName.Clear();
            txtHoursWorked.Clear();
            txtDependents.Clear();

            lblGross.Text = string.Empty;
            lblPAYEDeduction.Text = string.Empty;
            lblUIFDeduction.Text = string.Empty;
            lblMembershipFee.Text = string.Empty;
            lblTotalDeduction.Text = string.Empty;
            lblNetPay.Text = string.Empty;

            txtContractorName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult response = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo);
            if (response == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
