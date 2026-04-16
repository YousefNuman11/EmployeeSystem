namespace EmployeeApp.Models
{
    public class Manager : Employee
    {
        public int NumberOfDepartment { get; set; }
        public double PerformanceRating { get; set; }
    }
}