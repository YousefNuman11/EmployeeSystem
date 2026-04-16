using EmployeeApp.Dtos;
using EmployeeApp.Models.Enums;
using Employees.Extensions;
using Employees.Methods;
using System.Text.Json;
namespace EmployeeApp.Models
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var json = File.ReadAllText("employees.json");
            var employeesDto = JsonSerializer.Deserialize<List<EmployeeDto>>(json) ?? new List<EmployeeDto>();
            var employees = new List<Employee>();
            var EmployeeMethod = new EmployeeMethods();

            FillEmployeeData(employeesDto, employees);

            var sortedEmployeeByJoinDate = employees
                .Where(employee => !employee.IsDeleted)
                .OrderBy(employee => employee.JoinDate)
                .ToList();

            foreach (var employee in sortedEmployeeByJoinDate)
            {
                Console.WriteLine($"{employee.Id} - {employee.FullName} - {employee.Country} - {employee.Salary}");
            }

            var average = employees.GetAverageSalary();
            Console.WriteLine($"\nAverage Salary: {average}");

            var maxSalary = employees.GetMaxSalary();
            Console.WriteLine($"Max Salary: {maxSalary}");

            var minSalary = employees.GetMinSalary();
            Console.WriteLine($"Max Salary: {minSalary}");

            var males = employees.GetNumberOfMales();
            var females = employees.GetNumberOfFemales();
            Console.WriteLine($"Males: {males}, Females: {females}");

            while (true)
            {
                Console.WriteLine("\n1. Search by Full Name");
                Console.WriteLine("2. Search by Country Name");
                Console.WriteLine("3. Search for Deleted Employees");
                Console.WriteLine("4. Delete Employee");
                Console.WriteLine("5. Exit");
                Console.WriteLine("Choose a number from above");

                int question;
                if (!int.TryParse(Console.ReadLine(), out question))
                {
                    Console.WriteLine("Invalid input");
                    continue;
                }

                switch (question)
                {
                    case 1:
                        Console.WriteLine("Enter the FUll Name of the Employee");
                        string searchName = Console.ReadLine() ?? "";

                        var searchedName = employees 
                            .Where(employee => !employee.IsDeleted)
                            .Where(employee => employee.FullName.Contains(searchName, StringComparison.OrdinalIgnoreCase))
                            .ToList();

                        foreach (var employee in searchedName)
                        {
                            Console.WriteLine($"{employee.Id} - {employee.FullName}");

                        }
                        break;

                    case 2:
                        Console.WriteLine("Enter Country Name: ");
                        string country = Console.ReadLine() ?? "";

                        var countrySearch = employees 
                            .Where(employee => !employee.IsDeleted)
                            .Where(employee => employee.Country == country)
                            .ToList();

                        foreach (var employee in countrySearch)
                        {
                            Console.WriteLine($"{employee.Id} - {employee.FullName} - {employee.Country}");
                        }
                        break;

                    case 3:
                        var deletedEmployee = employees 
                            .Where(employee => employee.IsDeleted)
                            .ToList();

                        if (!deletedEmployee.Any())
                        {
                            Console.WriteLine("No one has been deleted yet");
                            break;
                        }

                        foreach (var employee in deletedEmployee)
                        {
                            Console.WriteLine($"{employee.Id} - {employee.FullName}");
                        }
                        break;

                    case 4:
                        Console.WriteLine("Enter employee ID to delete: ");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                        {
                            Console.WriteLine("Invalid ID");
                            break;
                        }

                        EmployeeMethod.deleteEmployee(employees, id);
                        Console.WriteLine("Employee deleted!");

                        Console.WriteLine("\n Employees after the delete: ");

                        var sortedEmployeesAfterTheDelete = employees
                            .Where(employee => !employee.IsDeleted)
                            .OrderBy(employee => employee.JoinDate)
                            .ToList();

                        foreach (var employee in sortedEmployeesAfterTheDelete)
                        {
                            Console.WriteLine($"\n{employee.Id} - {employee.FullName} - {employee.Country} - {employee.Salary}");
                        }

                        var averageAfterDelete = employees.GetAverageSalary();
                        Console.WriteLine($"\nAverage Salary: {averageAfterDelete}");

                        var maxSalaryAfterDelete = employees.GetMaxSalary();
                        Console.WriteLine($"Max Salary: {maxSalaryAfterDelete}");

                        var minSalaryAfterDelete = employees.GetMinSalary();
                        Console.WriteLine($"Min Salary: {minSalaryAfterDelete}");

                        var malesAfterDelete = employees.GetNumberOfMales();
                        var femalesAfterDelete = employees.GetNumberOfFemales();
                        Console.WriteLine($"Males: {malesAfterDelete}, Females: {femalesAfterDelete}");
                        break;

                    case 5:
                        return;

                    default:
                        Console.WriteLine("Please put valid choice.");
                        break;
                }
            }
        }
        public static void FillEmployeeData(List<EmployeeDto> employeesDto, List<Employee> employees)
        {
            foreach (var employee in employeesDto)
            {
                if (!Enum.TryParse<Gender>(employee.Gender, true, out var gender))
                {
                    continue;
                }

                var typeOfEmployee = employee.Type.Trim().ToLower();
                switch (typeOfEmployee)
                {
                    case "developer":
                        employees.Add(new Developer
                        {
                            Id = employee.Id,
                            FirstName = employee.FirstName,
                            LastName = employee.LastName,
                            Country = employee.Country,
                            Gender = gender,
                            JoinDate = employee.JoinDate,
                            Salary = employee.Salary
                        });
                        break;

                    case "hr":
                        employees.Add(new HR
                        {
                            Id = employee.Id,
                            FirstName = employee.FirstName,
                            LastName = employee.LastName,
                            Country = employee.Country,
                            Gender = gender,
                            JoinDate = employee.JoinDate,
                            Salary = employee.Salary
                        });
                        break;

                    case "manager":
                        employees.Add(new Manager
                        {
                            Id = employee.Id,
                            FirstName = employee.FirstName,
                            LastName = employee.LastName,
                            Country = employee.Country,
                            Gender = gender,
                            JoinDate = employee.JoinDate,
                            Salary = employee.Salary
                        });
                        break;

                    default:
                        Console.WriteLine($"Unknown type: {employee.Type}");
                        break;
                }
            }
        }
    }
}