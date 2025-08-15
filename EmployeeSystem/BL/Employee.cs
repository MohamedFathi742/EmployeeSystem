using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeSystem.BL;
public class Employee
{
    #region  Prop
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Addrese { get; set; } = string.Empty;
     List<Allowances> Allowance { get; set; } = new();
     List<Deductions> Deductions { get; set; } = new();
     List<Vacations> Vacations { get; set; } = new();
    double _Salary;
    public double Salary
    {
        set
        {
            if (value >= 3000)
                _Salary = value;
            else
                Console.WriteLine("cannot add salary < 3000");

        }

        get { return _Salary; }
    }
    int _Age;
    public int Age
    {
        set
        {
            if (value >= 22)
                _Age = value;
            else
                Console.WriteLine("cannot add age < 22");
        }

        get { return _Age; }
    }
    #endregion


    #region  Ctor
    public Employee()
    {
       

        Allowance = new();
        Deductions = new();
        Vacations = new();
    }

    public Employee(int id, string name, string addrese, double salary, int age)
    {
        Id = id;
        Name = name;
        Addrese = addrese;
        Salary = salary;
        Age = age;



    }


    public Employee(Employee employee)
    {
        employee = new();
    }

    #endregion


    #region Methodes
    public void PrintEmployeeInfo()
    {
        Allowances allowances = new();
        Deductions deductions = new();
        Vacations vacations = new();
        Console.WriteLine($"Employee Name =>\t{Name} ");
        Console.WriteLine("------******------------******------");
        Console.WriteLine($"Employee Addrese =>\t{Addrese} ");
        Console.WriteLine("------******------------******------");
        Console.WriteLine($"Employee Age =>\t{Age} ");
        Console.WriteLine("------******------------******------");
        Console.WriteLine($"Employee Salary =>\t{Salary}   ");
        

    }
    public void AddEmployeeAllowances(Allowances allowances)
    {
       

        Allowance.Add(allowances);


    }
    public void AddEmployeeDeductions(Deductions deductions)
    {

        Deductions.Add(deductions);


    }
    public void AddEmployeeVacations(Vacations vacations)
    {

        Vacations.Add(vacations);

    }
    public void PrintEmployeeAllowances()
    {
        foreach (var allowances in Allowance)
        {
            Console.WriteLine($"Allowance Name =>\t{allowances.AllowancName}");
            Console.WriteLine($"Allowance Amount =>\t {allowances.AllowanceAmount}");

        }

    }
    public void PrintEmployeeDeductions()
    {
        foreach (var deductions in Deductions)
        {
            Console.WriteLine($"Deduction Name =>\t{deductions.DeductionName}");
            Console.WriteLine($"Deduction Amount =>\t{deductions.DeductionAmount}");

        }

    }
    public void PrintEmployeeVacations()
    {
        foreach (var vacations in Vacations)
        {
            Console.WriteLine($"Vacation Start Date =>\t {vacations.StartDate}");
            Console.WriteLine($"Vacation End  Date =>\t{vacations.EndDate}");
            Console.WriteLine($"Vacation Count =>\t{vacations.Count}");
            Console.WriteLine($"Vacation Type =>\t{vacations.VacationType}");


        }

    }

    #endregion

}
