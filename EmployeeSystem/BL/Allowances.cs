using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeSystem.BL;
public class Allowances
{
    public string AllowancName { get; set; } = string.Empty;

    double _AllowanceAmount;
    public double AllowanceAmount 
    {
    set { if (value >=100)
            _AllowanceAmount = value;
    else
                Console.WriteLine("cannot add Allowance Amount < 100");
        }
    get { return _AllowanceAmount; }
    
    }

    public List<Employee> Employees { get; set; }=new ();


    public Allowances()
    {
        Employees=new ();
    }

}
