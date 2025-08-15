using EmployeeSystem.BL;

namespace EmployeeSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Wellcome To Employee System");
            Employee employee = new();
            Console.WriteLine("Plesse Enter Employee Name");
            employee.Name = Console.ReadLine()!;
            Console.WriteLine("------******------------******------");
            Console.WriteLine("Plesse Enter Employee Addrese");
            employee.Addrese = Console.ReadLine()!;
            Console.WriteLine("------******------------******------");
            Console.WriteLine("Plesse Enter Employee Age");
            employee.Age = Convert.ToInt32(Console.ReadLine()!);
            Console.WriteLine("------******------------******------");
            Console.WriteLine("Plesse Enter Employee Salary");
            employee.Salary = Convert.ToDouble(Console.ReadLine()!);


            Allowances allowances = new();
            Deductions deductions = new();
            Vacations vacations = new();
            Console.WriteLine("------******------------******------");
            Console.WriteLine("Now you will add [ Allowances - Deductions - Vacations ] for Employee");
            char userInput = 'n';
            while (userInput != 'q')
            {
                Console.WriteLine("------******------------******------");
                Console.WriteLine("[ Allowances ]");
                Console.WriteLine("------******------------******------");
                Console.WriteLine("Plesse Enter Allowanc Name");
                allowances.AllowancName= Console.ReadLine()!;
                Console.WriteLine("Plesse Enter Allowance Amount");
                allowances.AllowanceAmount=Convert.ToDouble( Console.ReadLine()!);
                 employee.AddEmployeeAllowances(allowances);
                Console.WriteLine("------******------------******------");
                Console.WriteLine("------******------------******------");
                Console.WriteLine("[ Deductions ]");
                Console.WriteLine("Plesse Enter Deduction Name");
                deductions.DeductionName = Console.ReadLine()!;
                Console.WriteLine("Plesse Enter Deduction Amount");
                deductions.DeductionAmount= Convert.ToDouble(Console.ReadLine()!);
                employee.AddEmployeeDeductions(deductions);
                Console.WriteLine("------******------------******------");
                Console.WriteLine("------******------------******------");
                Console.WriteLine(" [ Vacations ]");
                Console.WriteLine("Plesse Enter Vacations Start Date");
                vacations.StartDate=Convert.ToDateTime(Console.ReadLine()!);
                Console.WriteLine("Plesse Enter Vacations End Date");
                vacations.EndDate=Convert.ToDateTime(Console.ReadLine()!);
                Console.WriteLine("Plesse Enter Vacations Count");
                vacations.Count=Convert.ToInt32(Console.ReadLine()!);
                Console.WriteLine("Plesse Enter Vacations Type");
                vacations.VacationType=Console.ReadLine()!;
                employee.AddEmployeeVacations(vacations);
                Console.WriteLine("------******------------******------");
                Console.WriteLine("------******------------******------");
                Console.WriteLine("for exist press q");

                userInput = Convert.ToChar(Console.ReadLine()!);

            }

            employee.PrintEmployeeInfo();
            Console.WriteLine("------******------------******------");
            Console.WriteLine("------******------------******------");
            employee.PrintEmployeeAllowances();
            Console.WriteLine("------******------------******------");
            Console.WriteLine("------******------------******------");
            employee.PrintEmployeeDeductions();
            Console.WriteLine("------******------------******------");
            Console.WriteLine("------******------------******------");
            employee.PrintEmployeeVacations();
            Console.WriteLine("------******------------******------");
            Console.WriteLine($"Employee Salary After Allowance Amount  =>{employee.Salary + allowances.AllowanceAmount}   ");
            Console.WriteLine("------******------------******------");
            Console.WriteLine($"Employee Salary After Deduction Amount  =>{employee.Salary + (allowances.AllowanceAmount - deductions.DeductionAmount)}   ");

        }
    }
}
