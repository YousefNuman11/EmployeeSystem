using EmployeeApp.Models;
using EmployeeApp.Models.Enums;

namespace Employees.Extensions
{
    public static class EmployeeExtension
    {
        public static Employee? GetFirstOrDefault(this List<Employee> employees, int id)
        {
            foreach (var employee in employees)
            {
                if (employee.Id == id)
                {
                    return employee;
                }
            }
            return null;
        }
        public static decimal GetAverageSalary(this List<Employee> employees)
        {
            if (employees == null || employees.Count == 0)
            {
                return 0;
            }

            decimal sumOfEmployeesSalary = 0;
            int countOfNotDeleteEmployee = 0;

            foreach (var employee in employees)
            {
                if (employees.Count == 1)
                {
                    return employee.Salary;
                }

                if (!employee.IsDeleted)
                {
                    sumOfEmployeesSalary += employee.Salary;
                    countOfNotDeleteEmployee++;
                }
            }
            return countOfNotDeleteEmployee == 0 ? 0 : sumOfEmployeesSalary / countOfNotDeleteEmployee;
        }
        public static decimal GetMaxSalary(this List<Employee> employees)
        {
            decimal maxSalary = 0;

            foreach (var employee in employees)
            {
                if (!employee.IsDeleted && employee.Salary > maxSalary)
                {
                    maxSalary = employee.Salary;
                }
            }
            return maxSalary;
        }
        public static decimal GetMinSalary(this List<Employee> employees)
        {
            if (employees == null || employees.Count == 0)
                return 0;

            decimal? minSalary = null;

            foreach (var employee in employees)
            {
                if (!employee.IsDeleted)
                {
                    if (minSalary == null || employee.Salary < minSalary)
                    {
                        minSalary = employee.Salary;
                    }
                }
            }
            return minSalary ?? 0;
        }
        public static int GetNumberOfMales(this List<Employee> employees)
        {
            int males = 0;

            foreach (var employee in employees)
            {
                if (employee.Gender == Gender.Male && employee.IsDeleted == false) males++;
            }
            return males;
        }
        public static int GetNumberOfFemales(this List<Employee> employees)
        {
            int females = 0;

            foreach (var employee in employees)
            {
                if (employee.Gender == Gender.Female && employee.IsDeleted == false) females++;
            }
            return females;
        }
    }
}
