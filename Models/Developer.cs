namespace EmployeeApp.Models
{
    public class Developer : Employee
    {
        public int ProjectsDeployed { get; set; }
        public string SpecializedRoles { get; set; } = null!;
    }
}