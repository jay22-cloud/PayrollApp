using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PayrolllApp
{
    internal class PayrollCalculator
    {
        public const double HourlyRate = 950.00;
        public const double UIFRate = 0.01;
        public const double MembershipRate = 0.13;

        public static double CalculateGrossPay(double hoursWorked)
        {
            return hoursWorked * HourlyRate;
        }

        public static double CalculateUIF(double grossPay)
        {
            return grossPay * UIFRate;
        }

        public static double CalculateMembershipFee(double grossPay)
        {
            return grossPay * MembershipRate;
        }

        public static double CalculatePAYE(double grossPay, int dependents)
        {
            return (grossPay - (grossPay * 0.0575 * dependents)) * 0.25;
        }

        public static double CalculateNetPay(double grossPay,
                                             double uif,
                                             double paye,
                                             double membershipFee)
        {
            return grossPay - uif - paye - membershipFee;
        }
    }
}
