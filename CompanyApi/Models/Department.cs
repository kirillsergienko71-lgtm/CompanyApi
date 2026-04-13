namespace CompanyApi.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int CompanyId { get; set; }
        public Company Company { get; set; }

        public List<Employee> Employees { get; set; }
    }
}
