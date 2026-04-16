namespace EmployeeApp.Models
{
    public class HR : Employee
    {
        public int InterviewsConducted { get; set; }
        public int HiredEmployee { get; set; }
        public int FiredEmployees { get; set; }
    }
}