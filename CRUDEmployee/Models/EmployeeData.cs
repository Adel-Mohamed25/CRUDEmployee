namespace CRUDEmployee.Models
{
    public static class EmployeeData
    {
        public static List<Employee> Employees = new List<Employee>();
        private static int nextId = 1;

        public static int GenerateId() => nextId++;
    }
}
