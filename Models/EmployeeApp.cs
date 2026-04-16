using EmployeeApp.Models.Enums;

namespace EmployeeApp.Models
{
    public abstract class Employee : Person
    {
        public int Id { get; set; }
        public Gender Gender { get; set; }
        public DateTime JoinDate { get; set; }
        public decimal Salary { get; set; }
        public bool IsDeleted { get; set; }
    }
}
