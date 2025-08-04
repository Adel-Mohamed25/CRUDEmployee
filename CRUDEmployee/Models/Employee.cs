namespace CRUDEmployee.Models
{
    public class Employee
    {
        public int ID { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }

        public string Level => Salary > 10000 ? "Senior" : "Junior";
    }
}
