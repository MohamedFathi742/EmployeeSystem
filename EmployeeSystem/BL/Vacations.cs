using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeSystem.BL;
public class Vacations
{
    DateTime _StartDate;
    public DateTime StartDate 
    {
        set {
        if (value < DateTime.UtcNow)
                _StartDate = value;
        else
                Console.WriteLine("cannot add start date > to day");
        
        }
        get { return _StartDate; }
    }
   public DateTime EndDate { get; set; }

    int _Count;
    public int Count 
    {
        set {
            if (value > 0)
                _Count = value;
            else
                Console.WriteLine("cannot add count < 0");
        }
        get { return _Count; }
    
    }

    public string VacationType { get; set; } = string.Empty;



    public Vacations()
    {
        if (EndDate < StartDate)
        {
            Console.WriteLine("cannot add End Date < Start Date");
        }
      
    }
}
