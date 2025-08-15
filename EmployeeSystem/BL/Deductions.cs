using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeSystem.BL;
public class Deductions
{
    public string DeductionName { get; set; } = string.Empty;
    double _DeductionAmount;
    public double DeductionAmount
    {
        set
        {
            if (value >= 100)
                _DeductionAmount = value;
            else
                Console.WriteLine("cannot add Deduction Amount < 100");
        }
        get { return _DeductionAmount; }

    }




}
