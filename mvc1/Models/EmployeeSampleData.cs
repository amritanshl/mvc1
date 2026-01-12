namespace mvc1.Models
{
    public class EmployeeSampleData
    {
        public Employee GetEmpDetails(int empId)
        {
            Employee emp = new Employee()
            {
                Id = empId,
                Name = "John Doe",
                Department = "IT",
                Address = "123 Main St, Cityville",
                Salary = 60000.00M
            };
            return emp;
        }
    }
}
