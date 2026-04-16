namespace EmployeeApp.Models
{
    public abstract class Person
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Country { get; set; }
        public string FullName => $"{FirstName} {LastName}";
    }
}