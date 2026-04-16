namespace EmployeeApp.Dtos
{
    public class EmployeeDto
    {
        public string Type { get; set; } = null!;
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Country { get; set; }
        public string Gender { get; set; } = null!;
        public DateTime JoinDate { get; set; }
        public decimal Salary { get; set; }
    }
}