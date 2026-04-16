using EmployeeApp.Models;

namespace Employees.Methods
{
    public class EmployeeMethods
    {
        public void deleteEmployee(List<Employee> employees, int id)
        {
            var deletedEmployee = employees.FirstOrDefault(e => e.Id == id);
            if (deletedEmployee != null)
            {
                deletedEmployee.IsDeleted = true;
            }
        }
    }
}
